using Kode.Application.Common.Models;
using Kode.Application.Features.Cart.DTOs;
using MediatR;

namespace Kode.Application.Features.Cart.Queries.GetCart;

public record GetCartQuery : IRequest<CartDto>;
