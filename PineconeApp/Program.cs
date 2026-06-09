using AllMiniLmL6V2Sharp;
using Pinecone;
using System.Diagnostics;
using System.Xml.Linq;

string dbname = "testdb2";
string namespaceName = "MySpace";
var dsfile = "C:\\Work\\medium_post_titles.csv";

try
{
    var sentence = "This is an example sentence";
    using var embedder = new AllMiniLmL6V2Embedder();
    var embedding = embedder.GenerateEmbedding(sentence);

    var arr = embedding.ToArray();

    Console.WriteLine(arr.Length);

    //var pc = new PineconeClient(PineconeExt.API_KEY);
    //var idxPtr = pc.Index(dbname);

    //var dfraw = File.ReadAllLines(dsfile);
    //List<string[]> sss = new List<string[]>();
    //Console.WriteLine(dfraw.Length);


    //for(int i = 0; i< 10000; i++)
    //{
    //    if (dfraw[i].Contains(",\"\","))
    //    {
    //        continue;
    //    }
    //    else if(dfraw[i].Contains(",\"true\""))
    //    {
    //        continue;
    //    }
    //    else
    //        sss.Add(dfraw[i].Split(","));
    //}

    ////Console.WriteLine(sss[0][1]);
    //Console.WriteLine(sss.Count);
}
catch (Exception e)
{
    Logger.PrintErr(e.Message);
}

Logger.PrintErr("Hello, World!");