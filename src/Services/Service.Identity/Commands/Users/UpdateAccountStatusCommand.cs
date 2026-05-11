using AutoMapper;
using Infrastructure.Identity.Contexts;
using MediatR;
using Service.Identity.DTOs;
using SharedApplication.Authorize.Contracts;
using SharedDomain.Defaults;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.Identity.Commands.Users
{
    public class UpdateAccountStatusCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public bool Lock {  get; set; }
    }

    public class UpdateAccountStatusCommandHandler : IRequestHandler<UpdateAccountStatusCommand, bool>
    {
        private IIdentityService _identity;
        private ISQLRepository<IdentityContext, Site> _sites;
        private IUnitOfWork<IdentityContext> _unitOfWork;
        private IMapper _mapper;
        private ILogger<UpdateAccountStatusCommandHandler> _logger;

        public UpdateAccountStatusCommandHandler(IIdentityService identity,
            IMapper mapper, ISQLRepository<IdentityContext, Site> sites,
            IUnitOfWork<IdentityContext> unitOfWork, ILogger<UpdateAccountStatusCommandHandler> logger)
        {
            _identity = identity;
            _mapper = mapper;
            _sites = sites;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateAccountStatusCommand request, CancellationToken cancellationToken)
        {
            
            

            var rs = await _identity.SetLock(request.Id, request.Lock);

            if (!rs.Succeeded)
            {
                throw new NotFoundException("User not valid!");

            }




            return true;
        }
    }

}
