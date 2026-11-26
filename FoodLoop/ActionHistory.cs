using System.Collections.Generic;

namespace FoodLoop
{
    public class ActionHistory
    {
        private static Stack<string> actions = new Stack<string>();

        public void PushAction(string action)
        {
            actions.Push(action);
        }

        public string GetLatestAction()
        {
            if (actions.Count == 0)
            {
                return "No actions recorded.";
            }

            return actions.Peek();
        }

        public List<string> GetRecentActions()
        {
            return new List<string>(actions);
        }
    }
}