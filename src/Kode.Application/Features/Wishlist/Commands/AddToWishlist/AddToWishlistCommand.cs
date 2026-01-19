using Kode.Application.Common.Models;
using MediatR;

namespace Kode.Application.Features.Wishlist.Commands.AddToWishlist;

public record AddToWishlistCommand(Guid ProductId) : IRequest<Result>;
