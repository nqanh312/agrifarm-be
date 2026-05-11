using AutoMapper;
using EventBus.Utils;
using Infrastructure.Identity.Contexts;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using Service.Identity.Commands.Users;
using Service.Identity.DTOs.User;
using SharedApplication.Authorize;
using SharedApplication.Authorize.Contracts;
using SharedDomain.Defaults;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.Identity.Commands.Auth
{
    public class VerifyResetTokenCommand : IRequest<Guid>
    {
        public string Email { get; set; }
        public string Token { get; set;}
    }

    public class VerifyResetTokenCommandHandler : IRequestHandler<VerifyResetTokenCommand, Guid>
    {
        private IIdentityService _identity;
        private ISQLRepository<IdentityContext, Site> _sites;
        private readonly IMemoryCache _cache;
        private readonly IBus _bus;

        private IUnitOfWork<IdentityContext> _unitOfWork;
        private IMapper _mapper;
        private ILogger<VerifyResetTokenCommandHandler> _logger;

        public VerifyResetTokenCommandHandler(IIdentityService identity,
            IMapper mapper, ISQLRepository<IdentityContext, Site> sites,
            IUnitOfWork<IdentityContext> unitOfWork, ILogger<VerifyResetTokenCommandHandler> logger, 
            IMemoryCache cache, IBus bus)
        {
            _identity = identity;
            _mapper = mapper;
            _sites = sites;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _cache = cache;
            _bus = bus;
        }

        public async Task<Guid> Handle(VerifyResetTokenCommand request, CancellationToken cancellationToken)
        {
            var user = _identity.FindAccount(e => e.Email == request.Email);

            if (user == null 
                || _cache.TryGetValue(request.Email, out string cachedToken) 
                || !request.Token.Equals(cachedToken))
            {
                throw new BadRequestException();

            }
            _cache.Remove(request.Email);
            
            return user.Id;
        }
    }
}
