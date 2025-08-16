namespace CMSTrain.Client.Models.Responses.ClassTrainers;

public class GetAssignedTrainersDto : GetTrainersDto
{
    public string AssignedDate { get; set; }

    public string AssignedBy { get; set; }
}
