using System;
using System.Collections.Generic;
using System.Linq;
using Explores_of_Tomorrow.Domain.Interfaces;
using UnityEngine;
using Random = UnityEngine.Random;

public class ArtifactsController : MonoBehaviour
{
    [SerializeField]
    private List<Sprite> boneSprites = null;
    public List<Sprite> BoneSprites => boneSprites;
    
    [SerializeField]
    private Sprite _gemSprites = null;
    public Sprite GemSprites => _gemSprites;
    
    public IList<IArtifact> Artifacts { get; private set; }

    public void Init(IList<IArtifact> artifacts)
    {
        Artifacts = new List<IArtifact>(artifacts);
    }

    public ArtifactController PlaceArtifact()
    {
        var artifactController = new ArtifactController();
        var artifact = Artifacts.OrderBy(item => Random.Range(0, Artifacts.Count - 1)).First();
        Artifacts.Remove(artifact);
        Sprite artifactSprite = null;
        switch (artifact.Type)
        {
            case ArtifactType.Bone:
                artifactSprite = BoneSprites[artifact.Id];
                break;
            case ArtifactType.Relic:
                artifactSprite = GemSprites;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
        artifactController.Init(artifact, artifactSprite);
        
        return artifactController;
    }
}

public class ArtifactController
{
    public IArtifact Artifact { get; set; }
    public Sprite ArtifactSprite { get; set; }

    public void Init(IArtifact artifact, Sprite sprite)
    {
        Artifact = artifact;
        ArtifactSprite = sprite;
    }
}
