namespace Roadmaps.Core;

public class RoadmapManager
{
    Dictionary<string, Roadmap> roadmaps = new Dictionary<string, Roadmap>();

    public RoadmapManager()
    {
        
    }

    public void addRoadmap(Roadmap roadmap)
    {
        roadmaps.Add(roadmap.Id, roadmap);
    }

    public void removeRoadmap(Roadmap roadmap)
    {
        roadmaps.Remove(roadmap.Id);
    }

    public Roadmap getRoadmap(Roadmap roadmap)
    {
        return roadmaps[roadmap.Id];
    }
}