using Kode.Application.Common.Interfaces;
using Kode.Application.Common.Models;
using Kode.Domain.Entities;
using Kode.Domain.Interfaces;
using MediatR;

namespace Kode.Application.Features.Cart.Commands.RemoveFromCart;

public class RemoveFromCartCommandHandler : IRequestHandler<RemoveFromCartCommand, Result>
{
    private readonly IRepository<CartItem> _cartRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public RemoveFromCartCommandHandler(
        IRepository<CartItem> cartRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _cartRepository = cartRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(RemoveFromCartCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("Usuario no autenticado");

        var cartItem = await _cartRepository.GetByIdAsync(request.CartItemId, cancellationToken);
        if (cartItem == null || cartItem.UserId != userId)
        {
            return Result.Failure("Item no encontrado");
        }

        _cartRepository.Remove(cartItem);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
