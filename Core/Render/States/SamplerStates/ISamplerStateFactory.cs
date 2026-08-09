namespace Core.Render.States.SamplerStates
{
    public interface ISamplerStateFactory
    {
        ISamplerState CreateSamplerState(SamplerStateDescription description);
    }
}