using AutoMapper;
using Infrastructure.FarmSite.Contexts;
using MediatR;
using Service.FarmSite.DTOs.Farms;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmSite.Commands.Farms
{
    public class UpdateFarmCommandWithForm : IRequest<FullSiteResponse>
    {
        public Guid Id { get; set; }
        public SitePayLoadRequest SiteForm { get; set; }

    }

    public class UpdateFarmWithFormCommandHandler : IRequestHandler<UpdateFarmCommandWithForm, FullSiteResponse>
    {

        private readonly ISQLRepository<SiteContext, Site> _sites;
        private readonly IUnitOfWork<SiteContext> _context;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateFarmWithFormCommandHandler> _logger;

        public UpdateFarmWithFormCommandHandler(IUnitOfWork<SiteContext> context,
            ISQLRepository<SiteContext, Site> sites,
            IMapper mapper,
            ILogger<UpdateFarmWithFormCommandHandler> logger)
        {
            _context = context;
            _sites = sites;
            _mapper = mapper;
            _logger = logger;
        }



        public async Task<FullSiteResponse> Handle(UpdateFarmCommandWithForm request, CancellationToken cancellationToken)
        {
            var item = await _sites.GetOne(e => e.Id == request.Id);

            if (item == null)
            {
                throw new NotFoundException("Site not exist");
            }

            _mapper.Map(request.SiteForm, item);



            if (request.SiteForm.AvatarUploadImg != null)
            {
                if (!string.IsNullOrEmpty(item.AvatarImg))
                {
                    var oldFilePathDirectory = Path.Combine(Directory.GetCurrentDirectory(), item.AvatarImg);
                    if (File.Exists(oldFilePathDirectory))
                    {
                        File.Delete(oldFilePathDirectory);
                    }
                }

               // var filePathDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", request.SiteForm.AvatarUploadImg.FileName);
                var imagesDirectory = Path.Combine(System.IO.Directory.GetCurrentDirectory(), "wwwroot", "Images");
                System.IO.Directory.CreateDirectory(imagesDirectory); // Ensure directory exists

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + request.SiteForm.AvatarUploadImg.FileName;
                var filePath = Path.Combine(imagesDirectory, uniqueFileName);
                using (FileStream fileStream = File.Create(filePath))
                {
                    await request.SiteForm.AvatarUploadImg.CopyToAsync(fileStream);
                }
                item.AvatarImg = "/Images/" + request.SiteForm.AvatarUploadImg.FileName;

              
            }


         

            await _sites.UpdateAsync(item);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<FullSiteResponse>(item);
        }
    }
}
