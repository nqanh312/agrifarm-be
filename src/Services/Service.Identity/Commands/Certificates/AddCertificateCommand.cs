using AutoMapper;
using Infrastructure.Identity.Contexts;
using MediatR;
using Service.Identity.DTOs.Certificates;
using SharedApplication.Authorize.Contracts;
using SharedDomain.Defaults;
using SharedDomain.Entities.Users;
using SharedDomain.Repositories.Base;

namespace Service.Identity.Commands.Certificates
{
    public class AddCertificateCommand: IRequest<CertificateDetailResponse>
    {
        public Guid UserId { get; set; }
        public CertificateRequest Certificate { get; set; }
        public Guid? InspectorId { get; set; } = null;
    }

    public class AddCertificateCommandHandler : IRequestHandler<AddCertificateCommand, CertificateDetailResponse>
    {
        private ISQLRepository<IdentityContext, Certificate> _certs;
        private IUnitOfWork<IdentityContext> _unitOfWork;
        private IMapper _mapper;
        private ILogger<AddCertificateCommandHandler> _logger;

        public AddCertificateCommandHandler(
            IMapper mapper, ISQLRepository<IdentityContext, Certificate> certs,
            IUnitOfWork<IdentityContext> unitOfWork, 
            ILogger<AddCertificateCommandHandler> logger)
        {
            _mapper = mapper;
            _certs = certs;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<CertificateDetailResponse> Handle(AddCertificateCommand request, CancellationToken cancellationToken)
        {
            var cer = _mapper.Map<Certificate>(request.Certificate);
            cer.MemberId = request.UserId;
            cer.Decison = request.InspectorId == null ? DecisonOption.Waiting : DecisonOption.Yes;
            cer.InspectorId = request.InspectorId;
            
            await _certs.AddAsync(cer);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<CertificateDetailResponse>(cer);
        }
    }

}
