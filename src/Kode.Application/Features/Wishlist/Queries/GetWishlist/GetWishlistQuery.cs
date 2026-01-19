using Kode.Application.Features.Wishlist.DTOs;
using MediatR;

namespace Kode.Application.Features.Wishlist.Queries.GetWishlist;

public record GetWishlistQuery : IRequest<WishlistDto>;
