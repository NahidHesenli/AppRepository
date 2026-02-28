using Repository.Dtos;
using Repository.Models;

namespace Repository.Mappers
{
    public static class AppMapper
    {
        public static App toAppCreate(this AppCreate created)
        {
            return new App
            {
                Name = created.Name,
                Category = created.Category,
                Size = created.Size,
                Description = created.Description,
                LicenseStartYear = created.LicenseStartYear,
                LicenseEndYear = created.LicenseEndYear,

            };
        }
        public static AppRead toAppRead(this App Readed)
        {
            return new AppRead
            {
                Id = Readed.Id,
                Name = Readed.Name,
                Category = Readed.Category,
                Size = Readed.Size,
                Description = Readed.Description,
                LicenseStartYear = Readed.LicenseStartYear,
                LicenseEndYear = Readed.LicenseEndYear,

            };
        }
        public static void toAppEdit(this App readyapp,AppCreate editreadyapp)
        {
            readyapp.Name = editreadyapp.Name;
            readyapp.Category = editreadyapp.Category;
            readyapp.Size = editreadyapp.Size;
            readyapp.Description = editreadyapp.Description;
            readyapp.LicenseStartYear = editreadyapp.LicenseStartYear;
            readyapp.LicenseEndYear = editreadyapp.LicenseEndYear;
        }
    }
}
