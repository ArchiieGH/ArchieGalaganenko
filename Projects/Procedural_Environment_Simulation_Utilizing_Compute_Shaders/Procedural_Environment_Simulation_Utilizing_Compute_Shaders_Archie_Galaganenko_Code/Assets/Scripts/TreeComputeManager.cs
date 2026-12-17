using UnityEngine;
using Debug = UnityEngine.Debug;
using UnityEngine.Rendering;
using static System.Net.Mime.MediaTypeNames;

public class TreeComputeManager : MonoBehaviour
{
    [SerializeField] private ComputeShader treeComputeShader;
    [SerializeField] private EnvironmentManager environment;

    private ComputeBuffer treeBuffer;
    private TreeData[] treeDataArray;
    private int kernelIndex;
    private TreeComponent[] treeComponentArray;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        treeComponentArray = FindObjectsByType<TreeComponent>(FindObjectsSortMode.None);
        int count = treeComponentArray.Length;

        treeDataArray = new TreeData[count];
        for (int i = 0; i < count; i++)
        {
            treeDataArray[i] = treeComponentArray[i].GetTreeData();
        }
        treeBuffer = new ComputeBuffer(count, sizeof(float) * 12);
        treeBuffer.SetData(treeDataArray);

        kernelIndex = treeComputeShader.FindKernel("UpdateTrees");
        treeComputeShader.SetBuffer(kernelIndex, "trees", treeBuffer);
        treeComputeShader.SetInt("treeCount", count);
        treeComputeShader.SetFloat("competitionRadius", 3f);

    }

    // Update is called once per frame
    void Update()
    {
        treeComputeShader.SetFloat("sunlight", environment.sunlight);
        treeComputeShader.SetFloat("rainIntensity", environment.rainIntensity);
        treeComputeShader.SetInt("isRaining", environment.isRaining ? 1: 0);
        treeComputeShader.SetFloat("deltaTime", Time.deltaTime);

        int groups = Mathf.CeilToInt(treeDataArray.Length / 64f);
        treeComputeShader.Dispatch(kernelIndex, groups, 1, 1);

        AsyncGPUReadback.Request(treeBuffer, OnDataReceived);
    }

    void OnDataReceived(AsyncGPUReadbackRequest request)
    {
        if (!UnityEngine.Application.isPlaying) { return; }
        if (request.hasError || treeBuffer == null) { return; }
        var data = request.GetData<TreeData>();
        for (int i = 0; i < treeComponentArray.Length; i++)
        {
            treeDataArray[i] = data[i];
            treeComponentArray[i].ApplyFromData(treeDataArray[i]);
        }
    }

    void OnDestroy()
    {
        treeBuffer?.Release();
    }
}
