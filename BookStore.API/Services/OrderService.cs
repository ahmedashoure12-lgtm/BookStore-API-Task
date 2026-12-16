using System.Linq.Expressions;
using BookStore.API.Data;
using BookStore.API.DTOs;
using BookStore.API.Entities;
using BookStore.API.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;

    public OrderService(AppDbContext db)
    {
        _db = db;
    }

    private static readonly Dictionary<OrderStatus, OrderStatus[]> AllowedTransitions = new()
    {
        [OrderStatus.Pending] = new[] { OrderStatus.Paid, OrderStatus.Cancelled },
        [OrderStatus.Paid] = new[] { OrderStatus.Shipped, OrderStatus.Cancelled },
        [OrderStatus.Shipped] = new[] { OrderStatus.Delivered },
        [OrderStatus.Delivered] = Array.Empty<OrderStatus>(),
        [OrderStatus.Cancelled] = Array.Empty<OrderStatus>()
    };

    private static readonly Expression<Func<Order, OrderDto>> ToDtoExpression = o => new OrderDto
    {
        Id = o.Id,
        UserId = o.UserId,
        OrderDate = o.OrderDate,
        UpdatedAt = o.UpdatedAt,
        Status = o.Status,
        SubTotal = o.SubTotal,
        DiscountAmount = o.DiscountAmount,
        TotalAmount = o.TotalAmount,
        PromoCode = o.PromoCode,
        ShippingAddress = o.ShippingAddress,
        Items = o.OrderItems.Select(i => new OrderItemDto
        {
            BookId = i.BookId,
            BookTitle = i.BookTitle,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            LineTotal = i.UnitPrice * i.Quantity
        }).ToList()
    };

    private static readonly Func<Order, OrderDto> ToDto = ToDtoExpression.Compile();

    // ---------------- Checkout ----------------

    public async Task<OrderDto> CheckoutAsync(string userId, CheckoutDto dto, CancellationToken ct = default)
    {
        // أي Exception قبل الـ Commit بيعمل Rollback تلقائي عن طريق الـ Dispose
        await using var tx = await _db.Database.BeginTransactionAsync(ct);

        var cart = await _db.Carts
            .Include(c => c.Items).ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(c => c.UserId == userId, ct);

        if (cart is null || cart.Items.Count == 0)
            throw new BadRequestException("Your cart is empty.");

        var order = new Order
        {
            UserId = userId,
            ShippingAddress = dto.ShippingAddress.Trim(),
            Status = OrderStatus.Pending,
            OrderDate = DateTime.UtcNow
        };

        decimal subTotal = 0;
        foreach (var item in cart.Items.OrderBy(i => i.BookId))
        {
            var unitPrice = Pricing.FinalPrice(item.Book.Price, item.Book.DiscountPercentage);

            order.OrderItems.Add(new OrderItem
            {
                BookId = item.BookId,
                BookTitle = item.Book.Title,
                Quantity = item.Quantity,
                UnitPrice = unitPrice
            });

            subTotal += unitPrice * item.Quantity;
        }

        decimal discount = 0;
        if (!string.IsNullOrWhiteSpace(dto.PromoCode))
        {
            var code = dto.PromoCode.Trim();
            var promo = await _db.PromoCodes.AsNoTracking().FirstOrDefaultAsync(p => p.Code == code, ct);

            if (promo is null || !promo.IsActive || promo.ExpiryDate < DateTime.UtcNow)
                throw new BadRequestException("Invalid or expired promo code.");

            if (promo.MinimumOrderAmount.HasValue && subTotal < promo.MinimumOrderAmount.Value)
                throw new BadRequestException($"This promo code requires a minimum order of {promo.MinimumOrderAmount.Value:0.00}.");

            discount = Pricing.Round2(subTotal * promo.DiscountPercentage / 100m);
            order.PromoCode = promo.Code;
        }

        order.SubTotal = subTotal;
        order.DiscountAmount = discount;
        order.TotalAmount = Math.Max(0, subTotal - discount);

        // خصم المخزون: UPDATE واحد لكل كتاب بشرط (المخزون >= الكمية)
        foreach (var line in order.OrderItems)
        {
            var bookId = line.BookId;
            var quantity = line.Quantity;

            var affected = await _db.Books
                .Where(b => b.Id == bookId && b.StockQuantity >= quantity)
                .ExecuteUpdateAsync(s => s.SetProperty(b => b.StockQuantity, b => b.StockQuantity - quantity), ct);

            if (affected == 0)
                throw new ConflictException($"Insufficient stock for '{line.BookTitle}'.");
        }

        _db.Orders.Add(order);
        _db.CartItems.RemoveRange(cart.Items);
        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return ToDto(order);
    }

    // ---------------- العميل ----------------

    public Task<PagedResult<OrderDto>> GetMyOrdersAsync(string userId, PagingParameters paging, CancellationToken ct = default)
        => GetPagedAsync(_db.Orders.AsNoTracking().Where(o => o.UserId == userId), paging, ct);

    public async Task<OrderDto> GetMyOrderAsync(string userId, int orderId, CancellationToken ct = default)
    {
        var order = await _db.Orders
            .AsNoTracking()
            .Where(o => o.Id == orderId && o.UserId == userId)
            .Select(ToDtoExpression)
            .FirstOrDefaultAsync(ct);

        return order ?? throw new NotFoundException("Order not found.");
    }

    public async Task<OrderDto> CancelMyOrderAsync(string userId, int orderId, CancellationToken ct = default)
    {
        var order = await _db.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId, ct)
            ?? throw new NotFoundException("Order not found.");

        if (order.Status != OrderStatus.Pending)
            throw new ConflictException("Only pending orders can be cancelled by the customer.");

        return await ChangeStatusAsync(order, OrderStatus.Cancelled, ct);
    }

    // ---------------- الأدمن ----------------

    public Task<PagedResult<OrderDto>> GetAllAsync(OrderQueryParameters query, CancellationToken ct = default)
    {
        IQueryable<Order> orders = _db.Orders.AsNoTracking();

        if (query.Status.HasValue)
            orders = orders.Where(o => o.Status == query.Status.Value);

        if (!string.IsNullOrWhiteSpace(query.UserId))
            orders = orders.Where(o => o.UserId == query.UserId);

        return GetPagedAsync(orders, query, ct);
    }

    public async Task<OrderDto> GetByIdAsync(int orderId, CancellationToken ct = default)
    {
        var order = await _db.Orders
            .AsNoTracking()
            .Where(o => o.Id == orderId)
            .Select(ToDtoExpression)
            .FirstOrDefaultAsync(ct);

        return order ?? throw new NotFoundException("Order not found.");
    }

    public async Task<OrderDto> UpdateStatusAsync(int orderId, OrderStatus newStatus, CancellationToken ct = default)
    {
        var order = await _db.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == orderId, ct)
            ?? throw new NotFoundException("Order not found.");

        if (!AllowedTransitions[order.Status].Contains(newStatus))
            throw new ConflictException($"Cannot change order status from {order.Status} to {newStatus}.");

        return await ChangeStatusAsync(order, newStatus, ct);
    }

    // ---------------- مشترك ----------------

    private async Task<OrderDto> ChangeStatusAsync(Order order, OrderStatus newStatus, CancellationToken ct)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(ct);

        if (newStatus == OrderStatus.Cancelled)
        {
            foreach (var line in order.OrderItems)
            {
                var bookId = line.BookId;
                var quantity = line.Quantity;

                await _db.Books
                    .Where(b => b.Id == bookId)
                    .ExecuteUpdateAsync(s => s.SetProperty(b => b.StockQuantity, b => b.StockQuantity + quantity), ct);
            }
        }

        order.Status = newStatus;
        order.UpdatedAt = DateTime.UtcNow;

        // لو حد عدّل نفس الطلب في نفس اللحظة، SaveChanges بترمي DbUpdateConcurrencyException
        // والـ GlobalExceptionHandler بيحولها لـ 409، والـ Dispose بيعمل Rollback (ومنه إرجاع المخزون)
        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return ToDto(order);
    }

    private static async Task<PagedResult<OrderDto>> GetPagedAsync(IQueryable<Order> query, PagingParameters paging, CancellationToken ct)
    {
        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.Id)
            .Skip((paging.Page - 1) * paging.PageSize)
            .Take(paging.PageSize)
            .Select(ToDtoExpression)
            .ToListAsync(ct);

        return new PagedResult<OrderDto>
        {
            Items = items,
            Page = paging.Page,
            PageSize = paging.PageSize,
            TotalCount = total
        };
    }
}
