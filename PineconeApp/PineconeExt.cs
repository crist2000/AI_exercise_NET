using Pinecone;
//using Pinecone.Grpc;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

public class PineconeExt
{
    public static async Task UpsertVectorsAsync(IndexClient idxPtr, UpsertRequest rqst)
    {
        //var rqst = new UpsertRequest
        //{
        //    Namespace = namespaceName,
        //    Vectors = new[]
        //    {
        //        new Vector
        //        {
        //            Id = "A",
        //            Values = new[] { 0.1f, 0.1f, 0.1f, 0.1f, 0.1f, 0.1f, 0.1f, 0.1f },
        //            Metadata = new Metadata {
        //                ["genre"] = new("comedy"),
        //                ["year"] = new(2020),
        //            },
        //        },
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

    public static async Task<Pinecone.Index> CreateIndexAsync(PineconeClient pc, string name, int dimension)
    {
        var request = new CreateIndexRequest
        {
            Name = name,
            VectorType = VectorType.Dense,
            Dimension = dimension,
            Metric = MetricType.Cosine,
            Spec = new ServerlessIndexSpec
            {
                Serverless = new ServerlessSpec
                {
                    Cloud = ServerlessSpecCloud.Aws,
                    Region = Constants.REGION
                }
            }
        };

        var createIndexResponse = await pc.CreateIndexAsync(request);
        return createIndexResponse;
    }

    public static async Task DeleteIndexAsync(PineconeClient pc, string name)
    {
        await pc.DeleteIndexAsync(name);
    }

    public static async Task<Pinecone.DeleteResponse> DeleteAllRecords(IndexClient idxPtr, string namaspace)
    {
        var indexStatsResponse = await idxPtr.DescribeIndexStatsAsync(new DescribeIndexStatsRequest());

        if (indexStatsResponse.TotalVectorCount > 0)
        {
            var deleteResponse = await idxPtr.DeleteAsync(new DeleteRequest
            {
                DeleteAll = true,
                Namespace = namaspace,
            });

            return deleteResponse;
        }
        else
            Logger.PrintWarn($"No vectors found in database");
            return null;
    }
}

