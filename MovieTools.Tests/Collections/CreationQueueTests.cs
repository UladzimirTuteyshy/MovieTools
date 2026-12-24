using MovieTools.Core.Collections;

namespace MovieTools.Tests.Collections;

public class CreationQueueTests
{

    private static CreationQueue Create(params ReadOnlySpan<string> missing)
    {
        var queue = new CreationQueue();
        queue.Update([.. missing]);
        return queue;
    }

    [Test]
    public void Add_KnownId_QueuesItAndRemovesFromAvailable()
    {
        var queue = Create("f_A_2000", "f_B_2001");

        bool added = queue.Add("f_A_2000");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(added, Is.True);
            Assert.That(queue.Queued, Is.EqualTo(["f_A_2000"]));
            Assert.That(queue.GetAvailable(), Is.EqualTo(["f_B_2001"]));
        }
    }

    [Test]
    public void Add_UnknownId_IsRejected()
    {
        var queue = Create("f_A_2000");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(queue.Add("f_X_1999"), Is.False);
            Assert.That(queue.Queued, Is.Empty);
        }
    }

    [Test]
    public void Add_SameIdTwice_IsQueuedOnce()
    {
        var queue = Create("f_A_2000");
        queue.Add("f_A_2000");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(queue.Add("F_a_2000"), Is.False);
            Assert.That(queue.Queued, Has.Count.EqualTo(1));
        }
    }

    [Test]
    public void AddAll_QueuesEverythingNotYetQueued()
    {
        var queue = Create("f_A_2000", "f_B_2001", "s_C_2002");
        queue.Add("f_B_2001");

        queue.AddAll();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(queue.Queued, Is.EqualTo(["f_B_2001", "f_A_2000", "s_C_2002"]));
            Assert.That(queue.GetAvailable(), Is.Empty);
        }
    }

    [Test]
    public void Remove_ReturnsIdToAvailable()
    {
        var queue = Create("f_A_2000", "f_B_2001");
        queue.AddAll();

        queue.Remove(["f_A_2000"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(queue.Queued, Is.EqualTo(["f_B_2001"]));
            Assert.That(queue.GetAvailable(), Is.EqualTo(["f_A_2000"]));
        }
    }

    [Test]
    public void Update_DropsQueuedIdsThatAreNoLongerMissing()
    {
        var queue = Create("f_A_2000", "f_B_2001");
        queue.AddAll();

        queue.Update(["f_B_2001", "f_C_2002"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(queue.Queued, Is.EqualTo(["f_B_2001"]));
            Assert.That(queue.GetAvailable(), Is.EqualTo(["f_C_2002"]));
        }
    }

    [Test]
    public void Clear_EmptiesQueueAndKeepsAvailable()
    {
        var queue = Create("f_A_2000");
        queue.AddAll();

        queue.Clear();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(queue.Queued, Is.Empty);
            Assert.That(queue.GetAvailable(), Is.EqualTo(["f_A_2000"]));
        }
    }
}