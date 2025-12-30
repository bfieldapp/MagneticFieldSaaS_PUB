namespace MagneticFieldSaaS.UI.Services.Content;

public interface IModelDescriptionProvider
{
    ModelDescription? Get(string key);
}
