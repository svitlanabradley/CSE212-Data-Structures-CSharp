using Microsoft.VisualStudio.TestTools.UnitTesting;

// TODO Problem 2 - Write and run test cases and fix the code to match requirements.

[TestClass]
public class PriorityQueueTests
{
    [TestMethod]
    // Scenario: Enqueue several items with different priorities and dequeue once.
    // Expected Result: Sue
    // Defect(s) Found: dequeue did not always select the highest priority item because the last item in the queue was not checked.
    public void TestPriorityQueue_1()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Bob", 1);
        priorityQueue.Enqueue("Tim", 2);
        priorityQueue.Enqueue("Sue", 5);

        var result = priorityQueue.Dequeue();

        Assert.AreEqual("Sue", result);
    }

    [TestMethod]
    // Scenario: Enqueue several items with the same highest priority.
    // Expected Result: Bob
    // Defect(s) Found:  when multiple items had the same highest priority, the queue did not consistently remove the first one in FIFO order.
    public void TestPriorityQueue_2()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Bob", 5);
        priorityQueue.Enqueue("Tim", 5);
        priorityQueue.Enqueue("Sue", 3);

        var result = priorityQueue.Dequeue();

        Assert.AreEqual("Bob", result);
    }

    [TestMethod]
    // Scenario: Dequeue twice from a queue to verify the first removed item is no longer in the queue.
    // Expected Result: First = Tim, second = Sue.
    // Defect(s) Found:  Dequeue returned a value but did not remove it from the queue.
    public void TestPriorityQueue_3()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Bob", 1);
        priorityQueue.Enqueue("Tim", 5);
        priorityQueue.Enqueue("Sue", 3);

        var first = priorityQueue.Dequeue();
        var second = priorityQueue.Dequeue();

        Assert.AreEqual("Tim", first);
        Assert.AreEqual("Sue", second);
    }

}

