namespace billboard_app.Services.Screens.Models;

public class CreateScreenRequest : ScreenDetailsRequest
{
    public bool IsActive { get; set; } = true;
}