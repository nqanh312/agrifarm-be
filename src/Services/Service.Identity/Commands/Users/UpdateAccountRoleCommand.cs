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
    public class UpdateAccountRoleCommand : IRequest<UserDetailResponse>
    {
        public Guid Id { get; set; }
        public UpRoleRequest Payload { get; set; }
    }

    public class UpdateAccountRoleCommandHandler : IRequestHandler<UpdateAccountRoleCommand, UserDetailResponse>
    {
        private IIdentityService _identity;
        private ISQLRepository<IdentityContext, Site> _sites;
        private IUnitOfWork<IdentityContext> _unitOfWork;
        private IMapper _mapper;
        private ILogger<UpdateAccountRoleCommandHandler> _logger;

        public UpdateAccountRoleCommandHandler(IIdentityService identity,
            IMapper mapper, ISQLRepository<IdentityContext, Site> sites,
            IUnitOfWork<IdentityContext> unitOfWork, ILogger<UpdateAccountRoleCommandHandler> logger)
        {
            _identity = identity;
            _mapper = mapper;
            _sites = sites;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<UserDetailResponse> Handle(UpdateAccountRoleCommand request, CancellationToken cancellationToken)
        {
            if(request.Payload.Role == AccountType.SuperAdmin || request.Payload.Role == AccountType.Admin)
            {
                throw new BadRequestException();
            }

            var user = _identity.FindAccount(e => e.Id == request.Id);
            if (user == null)
            {
                throw new NotFoundException("User not valid!");

            }

            await _identity.AssignToRole(user, request.Payload.Role);


            return _mapper.Map<UserDetailResponse>(user);
        }
    }

}
