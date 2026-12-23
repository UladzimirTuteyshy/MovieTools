using MovieTools.Core.Files;

namespace MovieTools.Tests.Files;

public class RollbackTests
{
    [Test]
    public void Run_StepFails_UndoesTheOthersAndReturnsTheFailedOne()
    {
        var undone = new List<int>();

        var failed = Rollback.Run([1, 2, 3], step =>
        {
            if (step == 2) throw new IOException("busy");
            undone.Add(step);
        });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(undone, Is.EqualTo([1, 3]));
            Assert.That(failed, Is.EqualTo([2]));
        }
    }

    [Test]
    public void Failure_KeepsTheCauseAndNamesTheFiles()
    {
        var cause = new IOException("Disk error.");

        var failure = Rollback.Failure(cause, ["a.jpg", "b.jpg"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(failure.Message, Is.EqualTo("Disk error. Could not be restored: a.jpg, b.jpg."));
            Assert.That(failure.InnerException, Is.SameAs(cause));
        }
    }
}