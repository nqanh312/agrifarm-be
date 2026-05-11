using AutoMapper;
using Infrastructure.Identity.Contexts;
using MediatR;
using Service.Identity.DTOs.User;
using SharedApplication.Authorize.Contracts;
using SharedDomain.Defaults;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.Identity.Commands.Users
{
    public class ChangeAccountPasswordCommand : IRequest<bool>
    {
        public Guid UserId { get; set; }
        public string NewPassword { get; set; }
    }

    public class ChangeAccountPasswordCommandHandler : IRequestHandler<ChangeAccountPasswordCommand, bool>
    {
        private IIdentityService _identity;
        private ISQLRepository<IdentityContext, Site> _sites;
        private IUnitOfWork<IdentityContext> _unitOfWork;
        private IMapper _mapper;
        private ILogger<ChangeAccountPasswordCommandHandler> _logger;

        public ChangeAccountPasswordCommandHandler(IIdentityService identity,
            IMapper mapper, ISQLRepository<IdentityContext, Site> sites,
            IUnitOfWork<IdentityContext> unitOfWork, ILogger<ChangeAccountPasswordCommandHandler> logger)
        {
            _identity = identity;
            _mapper = mapper;
            _sites = sites;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(ChangeAccountPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = _identity.FindAccount(e => e.Id == request.UserId);
            if (user == null)
            {
                throw new NotFoundException("User not valid!");

            }
            var rs = await _identity.ChangePassword(user, request.NewPassword);

            

            return rs.Succeeded;
        }
    }

}
