using AutoMapper;
using Infrastructure.Identity.Contexts;
using MediatR;
using Service.Identity.DTOs.Certificates;
using SharedDomain.Defaults;
using SharedDomain.Entities.Users;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.Identity.Commands.Certificates
{
    public class InspectCertificateCommand : IRequest<CertificateDetailResponse>
    {
        public Guid Id { get; set; }
        public InspectCertificateRequest Inspect { get; set; }
        public Guid InspectorId { get; set; }
    }

    public class InspectCertificateCommandHandler : IRequestHandler<InspectCertificateCommand, CertificateDetailResponse>
    {
        private ISQLRepository<IdentityContext, Certificate> _certs;
        private IUnitOfWork<IdentityContext> _unitOfWork;
        private IMapper _mapper;
        private ILogger<InspectCertificateCommandHandler> _logger;

        public InspectCertificateCommandHandler(
            IMapper mapper, ISQLRepository<IdentityContext, Certificate> certs,
            IUnitOfWork<IdentityContext> unitOfWork,
            ILogger<InspectCertificateCommandHandler> logger)
        {

            _mapper = mapper;
            _certs = certs;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<CertificateDetailResponse> Handle(InspectCertificateCommand request, CancellationToken cancellationToken)
        {


            var cer = await _certs.GetOne(x => x.Id == request.Id);
            if(cer == null)
            {
                throw new NotFoundException();
            }

            cer.Decison = request.Inspect.Decision?DecisonOption.Yes:DecisonOption.No;
            cer.InspectorId = request.InspectorId;
            cer.InspectorNotes = request.Inspect.Notes;
            cer.DecisionDate = DateTime.Now;

            await _certs.UpdateAsync(cer);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<CertificateDetailResponse>(cer);
        }
    }
}
