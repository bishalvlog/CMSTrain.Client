using MudBlazor;
using Microsoft.AspNetCore.Components;
using CMSTrain.Client.Models.Constants;
using CMSTrain.Client.Models.Responses.Certification;
using CMSTrain.Client.Models.Requests.Configuration.Training;

namespace CMSTrain.Client.Pages.State.Certification;

public partial class CertificationInformation
{
    [Parameter] public GetCertificationDetails Certification { get; set; } = new();
    
    protected override async Task OnInitializedAsync()
    {
        await GetTrainingCertificationDetails();
    }

    #region Certification Configuration
    private TrainingCertificationConfigurationDownload TrainingCertificationConfiguration { get; set; } = new();

    private async Task GetTrainingCertificationDetails()
    {
        try
        {
            if (Certification.TrainingId == Guid.Empty) return;
            
            var response = await ConfigurationService.GetTrainingCertificationConfigurationByKey(Certification.TrainingId, TrainingConfiguration.CERTIFICATIONS.ToString());

            if (response?.Result != null)
            {
                TrainingCertificationConfiguration = response.Result;
                
                var certificationFilePath = Path.Combine(Constants.FilePath.CertificationsImagesFilePath, Certification.TrainingId.ToString());

                TrainingCertificationConfiguration.Certification.PrimaryLogo =
                    FileManager.FetchFileUrl(TrainingCertificationConfiguration.Certification.PrimaryLogo,
                        certificationFilePath);
                
                TrainingCertificationConfiguration.Certification.SecondaryLogo =
                    FileManager.FetchFileUrl(TrainingCertificationConfiguration.Certification.SecondaryLogo,
                        certificationFilePath);
                
                TrainingCertificationConfiguration.Certification.Signature =
                    FileManager.FetchFileUrl(TrainingCertificationConfiguration.Certification.Signature,
                        certificationFilePath);
            }
            else
            {
                TrainingCertificationConfiguration.Certification.PrimaryColor = "#18B2E6";
                TrainingCertificationConfiguration.Certification.SecondaryColor = "#232D68";
                TrainingCertificationConfiguration.Certification.TertiaryColor = "#FFFFFF";
            }
        }
        catch (Exception ex)
        {
            SnackbarService.ShowSnackbar(ex.Message, Severity.Error, Variant.Outlined);
        }
    }
    #endregion
}