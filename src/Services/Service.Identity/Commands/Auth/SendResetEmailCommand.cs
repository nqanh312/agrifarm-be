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
    public class SendResetEmailCommand : IRequest
    {
        public string Email { get; set; }
    }

    public class SendResetEmailCommandHandler : IRequestHandler<SendResetEmailCommand>
    {
        private IIdentityService _identity;
        private ISQLRepository<IdentityContext, Site> _sites;
        private readonly IMemoryCache _cache;
        private readonly IBus _bus;

        private IUnitOfWork<IdentityContext> _unitOfWork;
        private IMapper _mapper;
        private ILogger<SendResetEmailCommandHandler> _logger;

        public SendResetEmailCommandHandler(IIdentityService identity,
            IMapper mapper, ISQLRepository<IdentityContext, Site> sites,
            IUnitOfWork<IdentityContext> unitOfWork, ILogger<SendResetEmailCommandHandler> logger, 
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

        public async Task<Unit> Handle(SendResetEmailCommand request, CancellationToken cancellationToken)
        {

            var user = _identity.FindAccount(e => e.Email == request.Email);

            if (user == null)
            {
                throw new BadRequestException("User not valid!");

            }

            var token = HashCodeGenerator.GenerateCode();

            _cache.Set(request.Email, token, TimeSpan.FromDays(1));

            await _bus.SendVerifyToken(new()
            {
                ToEmail = request.Email,
                Token = token
            });


            return Unit.Value;
        }
    }
}
