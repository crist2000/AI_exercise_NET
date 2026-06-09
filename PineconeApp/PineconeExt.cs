using Pinecone;
//using Pinecone.Grpc;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

public class PineconeExt
{
    public const string API_KEY = "pcsk_2MQACG_ThnZW3UXCXRLTYsDvep2LpqERNKpsFXQQnyhh9uRJmvQG73TnY1TFxS2QyJauUm";
    const string REGION = "us-east-1";

    public static async Task UpsertVectorsAsync(IndexClient idxPtr, UpsertRequest rqst)
    {
        //var upRqst = new UpdateRequest
        //{
        //    Id = "A",
        //    Namespace = namespaceName,
        //    Values = new[] { 5.1f, 5.1f, 5.1f, 5.1f },
        //    SetMetadata = new Metadata
        //    {
        //        ["genre"] = new("SciFi"),
        //        ["year"] = new(2026),
        //    },
        //};

        var upsertResponse = await idxPtr.UpsertAsync(rqst);
    }

    public static async Task UpdateVectorsAsync(IndexClient idxPtr, UpdateRequest rqst)
    {
        //var vec1 = new Vector
        //{
        //    Id = "Vec2",
        //    Values = new[] { 0.1f, 0.1f, 0.1f, 0.1f },
        //    Metadata = new Metadata
        //    {
        //        ["genre"] = new("BSS"),
        //        ["year"] = new(2020),
        //    },
        //};

        //var upsertRqst = new UpsertRequest
        //{
        //    Vectors = new[] { vec1 },
        //    Namespace = ns,
        //};

        var upsertResponse = await idxPtr.UpdateAsync(rqst);
    }

    public static async Task QueryIndexAsync(IndexClient idxPtr, QueryRequest rqst)
    {
        //var rqst = new QueryRequest
        //{
        //    Vector = new[] { 100.3f, 100.3f, 100.3f, 1.3f },
        //    Namespace = "MySpace",
        //    TopK = 3,
        //    IncludeValues = true,
        //    IncludeMetadata = true,
        //    Filter = new Metadata
        //    {
        //        ["genre"] =
        //            new Metadata
        //            {
        //                ["$eq"] = "SciFi",
        //            }
        //    }
        //};

        var resp = await idxPtr.QueryAsync(rqst);

        //Console.WriteLine(resp);
        Console.WriteLine(resp.Matches.ToArray()[0].Values.Value.ToArray()[0]);
        Console.WriteLine(resp.Matches.ToArray()[0].Metadata["genre"]);
        Console.WriteLine(resp.Matches.ToArray()[0].Id);
        Console.WriteLine(resp.Matches.ToArray()[0].Score);
    }

    public static async Task FetchIndexByIdAsync(IndexClient idxPtr, FetchRequest rqst)
    {
        //var rqst = new FetchRequest
        //{
        //    Ids = new List<string> { "A", "C" },
        //    Namespace = namespaceName
        //};

        var resp = await idxPtr.FetchAsync(rqst);

        foreach (var items in resp.Vectors)
        {
            Console.WriteLine(items.Key);
            Console.WriteLine(string.Join(", ", items.Value.Values.Value.ToArray()));
            Console.WriteLine(items.Value.Metadata);
            Console.WriteLine("_____________________");
        }
    }

    public static void WriteIndexList(PineconeClient pc)
    {
        var Idxs = pc.ListIndexesAsync();

        List<Pinecone.Index> alist = Idxs.Result.Indexes.ToList();
        alist.ForEach(x => Console.WriteLine($"{x.Name}:{x.Dimension}:{x.Metric}"));
    }

    public static async Task WriteNamespaceListAsync(IndexClient idxPtr)
    {
        var namespaces = await idxPtr.ListNamespacesAsync(new ListNamespacesRequest());

        Console.WriteLine(namespaces);
    }

    public static async Task CreateIndexAsync(PineconeClient pc, string name)
    {
        var request = new CreateIndexRequest
        {
            Name = name,
            Dimension = 4,
            Metric = MetricType.Cosine,
            Spec = new ServerlessIndexSpec
            {
                Serverless = new ServerlessSpec
                {
                    Cloud = ServerlessSpecCloud.Aws,
                    Region = REGION
                }
            }
        };

        var createIndexResponse = await pc.CreateIndexAsync(request);
    }
}

