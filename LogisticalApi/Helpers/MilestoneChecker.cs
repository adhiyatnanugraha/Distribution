using MongoDB.Bson;

namespace LogisticalApi.Helpers
{
    public class MilestoneChecker
    {
        public BsonDocument[] PipelineGetMilestoneStatusCounts(BsonDocument filter )
        {
            var today = DateTime.Today;

            var pipeline = new BsonDocument[]
            {
               // Match filter awal
                new BsonDocument("$match", filter),

                // Unwind MilestoneCollection untuk memproses setiap milestone secara terpisah
                new BsonDocument("$unwind", "$UniversalShipmentData.Shipment.MilestoneCollection"),

                // Sort untuk memastikan kita mengambil milestone yang pertama berdasarkan Sequence
                new BsonDocument("$sort", new BsonDocument("UniversalShipmentData.Shipment.MilestoneCollection.Sequence", 1)),

                // Group kembali menjadi satu dokumen per shipment, dengan hanya mengambil milestone pertama
                new BsonDocument("$group", new BsonDocument
                {
                    { "_id", "$_id" },
                    { "FirstMilestone", new BsonDocument("$first", "$UniversalShipmentData.Shipment.MilestoneCollection") },
                }),

                // Filter untuk memastikan MilestoneCollection tidak kosong
                new BsonDocument("$match", new BsonDocument("FirstMilestone", new BsonDocument("$ne", BsonNull.Value))),

                // Add fields untuk menentukan status berdasarkan kondisi
                new BsonDocument("$addFields", new BsonDocument
                {
                    { "status", new BsonDocument("$cond", new BsonArray
                    {
                        new BsonDocument("$and", new BsonArray
                        {
                            new BsonDocument("$eq", new BsonArray { "$FirstMilestone.ActualDate", BsonNull.Value }),
                            new BsonDocument("$lt", new BsonArray { today, "$FirstMilestone.EstimatedDate" })
                        }),
                        "delayed",
                        new BsonDocument("$cond", new BsonArray
                        {
                            new BsonDocument("$lte", new BsonArray { "$FirstMilestone.ActualDate", "$FirstMilestone.EstimatedDate" }),
                            "completed",
                            "completedLate"
                        })
                    })}
                }),

                // Group by status dan count
                new BsonDocument("$group", new BsonDocument
                {
                    { "_id", "$status" },
                    { "count", new BsonDocument("$sum", 1) }
                }),

                // Project hasilnya ke dalam format yang lebih mudah dibaca
                new BsonDocument("$project", new BsonDocument
                {
                    { "_id", 0 },
                    { "status", "$_id" },
                    { "count", 1 }
                })
            };
            return pipeline;
        }
    }

}