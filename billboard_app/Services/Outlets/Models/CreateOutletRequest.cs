namespace billboard_app.Services.Outlets.Models;

public class CreateOutletRequest : OutletDetailsRequest
{
    public bool IsActive { get; set; } = true;
}