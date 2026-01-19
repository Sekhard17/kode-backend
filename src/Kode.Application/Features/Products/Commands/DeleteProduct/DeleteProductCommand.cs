using Kode.Application.Common.Models;
using MediatR;

namespace Kode.Application.Features.Products.Commands.DeleteProduct;

public record DeleteProductCommand(Guid Id) : IRequest<Result>;
