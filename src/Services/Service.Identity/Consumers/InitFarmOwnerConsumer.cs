using EventBus.Events;
using EventBus.Events.Messages;
using EventBus.Utils;
using Infrastructure.Identity.Contexts;
using MassTransit;
using MediatR;
using Service.Identity.Commands.Users;
using SharedApplication.Authorize;
using SharedDomain.Defaults;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Entities.Users;
using SharedDomain.Repositories.Base;

namespace Service.Identity.Consumers
{
    public class InitFarmOwnerConsumer : IConsumer<IntegrationEvent<InitFarmOwnerEvent>>
    {
        private IMediator _mediator;
        private ILogger<InitFarmOwnerConsumer> _logger;
        private ISQLRepository<IdentityContext, Site> _sites;
        private IUnitOfWork<IdentityContext> _unitOfWork;
        private IBus _bus;

        public InitFarmOwnerConsumer(IMediator mediator,
            ILogger<InitFarmOwnerConsumer> logger,
            ISQLRepository<IdentityContext, Site> sites,
            IUnitOfWork<IdentityContext> unitOfWork,
            IBus bus)
        {
            _mediator = mediator;
            _logger = logger;
            _sites = sites;
            _unitOfWork = unitOfWork;
            _bus = bus;
        }

        public async Task Consume(ConsumeContext<IntegrationEvent<InitFarmOwnerEvent>> context)
        {
            
            var data = context.Message.Data;

            await _sites.AddAsync(new()
            {
                Id = data.SiteId,
                SiteCode = data.SiteCode,
                Name = data.SiteName
            });

            await _unitOfWork.SaveChangesAsync();

            var pass = HashCodeGenerator.GenerateCode();

            var createCmd = new CreateMemberCommand
            {
                Staff = new()
                {
                    FirstName = data.FirstName,
                    LastName = data.LastName,
                    Password = pass,
                    UserName = data.Email
                },
                
                SiteId = data.SiteId,
                AccountType = AccountType.Admin
            };

            var rs = await _mediator.Send(createCmd);

            _logger.LogInformation($"[init-consumer][{DateTime.Now}] [{data.Email}]: {pass}");

            await _bus.SendWelcomeMail(new()
            {
                FullName = $"{data.FirstName} {data.LastName}",
                Password = pass,
                SiteName = data.SiteName,
                ToEmail = data.Email
            });

        }
    }
}
