namespace CMSTrain.Client.Models.Requests.Resource;

public class ResourceGenerateQrCodeDto
{
    public Guid ModuleId { get; set; }
    
    public bool IsMaterialForTraining { get; set; }
}