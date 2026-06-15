using AllMiniLmL6V2Sharp;
using Pinecone;
using System.Diagnostics;
using System.Xml.Linq;

string dbname = "testdb2";
string namespaceName = "MySpace";
var datasetfile = "C:\\Work\\medium_post_titles_10.csv";

void LambdaMethod()
{
    Func<int, int> sqr = x => x * x; //old
    var sqr1 = (int x) => x * x;     //new 

    int[] values = { 3, 7, 10 };
    var items = values.Select(sqr1);

    foreach (int item in items)
    {
        Console.WriteLine(item);
    }
}

try
{
    var pc = new PineconeClient(Constants.API_KEY);
    ////PineconeExt.CreateIndexAsync(pc, dbname, 384).Wait();    
    var idxPtr = pc.Index(dbname);
    PineconeExt.DeleteAllRecords(idxPtr, namespaceName).Wait();


    var dfraw = File.ReadAllLines(datasetfile);
    List<string[]> sss = new List<string[]>();

    for (int i = 0; i < 10; i++)
    {
        if (dfraw[i].Contains(",\"\","))
        {
            continue;
        }
        //else if (dfraw[i].Contains(",\"true\""))
        //{
        //    continue;
        //}
        else
            sss.Add(dfraw[i].Split(","));
    }

    int count = 0;
    List<UpsertRequest> requests = new();

    sss.ForEach(x =>
    {
        using var embedder = new AllMiniLmL6V2Embedder();
        var embedding = embedder.GenerateEmbedding(x[2]);

        requests.Add
        (
            new UpsertRequest
            {
                Namespace = namespaceName,
                Vectors = new[]
                {
                    new Vector
                    {
                        Id = count.ToString(),
                        Values = embedding.ToArray(),
                        Metadata = new Metadata {
                            ["category"] = (x[0]),
                            ["subtitle"] = (x[2]),
                        },
                    },
                },
            }
        );

        Logger.PrintSamePos(count.ToString());
        count++;
    });

    requests.ForEach(rqst => PineconeExt.UpsertVectorsAsync(idxPtr, rqst).Wait());
}
catch (Exception e)
{
    Logger.PrintErr(e.Message);
}

Logger.PrintErr("Hello, World!");