namespace Roadmaps.Core;

public class Roadmap
{
    public String Id { get; set; }
    public String Title { get; set; }
    public String Description { get; set; }

    public List<Phase> Phases { get; set; }

    public class Phase
    {
        public String Id { get; set; }
        public String Title { get; set; }
        public String Description { get; set; }
        public String ExpectedOutcome { get; set; }
        public String KeyConcepts { get; set; }
        public String Decisions { get; set; }
        public String Constrains { get; set; }
        public String Risks { get; set; }
        public String Notes { get; set; }
        // public String Status { get; set; }
        public List<Task> Tasks { get; set; }
    }

    public class Task
    {
        public String Id { get; set; }
        public String Title { get; set; }
        public String Description { get; set; }
        public String AccepatanceCriteria { get; set; }
        // public String DependsOn { get; set; }
        public String Resources { get; set; }
        public String Notes { get; set; }
        // public String Status { get; set; }
        public String Type { get; set; }
    }
}