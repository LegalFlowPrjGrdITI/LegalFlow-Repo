public class TestAiCommandHandler
    : ResponseHandler,
      IRequestHandler<TestAiCommand, Response<string>>
{

    public TestAiCommandHandler(IStringLocalizer<SharedResources> stringLocalizer) : base(stringLocalizer)
    {
        
    }

    public Task<Response<string>> Handle(
        TestAiCommand request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(
            Success("AI pipeline is working."));
    }
}