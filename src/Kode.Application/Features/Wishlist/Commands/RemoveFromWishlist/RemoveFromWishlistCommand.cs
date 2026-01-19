using Kode.Application.Common.Models;
using MediatR;

namespace Kode.Application.Features.Wishlist.Commands.RemoveFromWishlist;

public record RemoveFromWishlistCommand(Guid ProductId) : IRequest<Result>;
