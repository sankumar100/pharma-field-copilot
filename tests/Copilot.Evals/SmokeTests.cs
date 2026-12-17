using Copilot.Agent;

namespace Copilot.Evals;

// Placeholder until the eval suite lands in Week 8.
public class SmokeTests
{
    [Fact]
    public void Agent_can_be_created()
    {
        Assert.Equal("pharma-field-copilot", new CopilotAgent().Name);
    }
}
