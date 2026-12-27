static class AttemptQueue
{
    // Условие: README.md, пункт 1.
    public static List<int> DefenseOrder(List<int> teams, List<int> failFirst)
    {
        Queue<int> queue = new Queue<int>(teams);
        HashSet<int> failed = new HashSet<int>(failFirst);
        List<int> order = new List<int>();

        while (queue.Count > 0)
        {
            int team = queue.Dequeue();
            order.Add(team);
            if (failed.Remove(team))
                queue.Enqueue(team);
        }
        return order;
    }
}
