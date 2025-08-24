using LogisticalApi.Services.Interface;
using HtmlAgilityPack;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Models;

using Newtonsoft.Json;
//using System.Text.Json;
using LogisticalApi.Models.SSEResponse;

namespace LogisticalApi.Services
{

    public class WebScrapingService : IWebScrapingService
    {

        private readonly IMDbIFBNewsRepository _iFBNewsRepository;
        private readonly IMDbSSERepository _sSERepository;

        public WebScrapingService(IMDbIFBNewsRepository iFBNewsRepository, IMDbSSERepository sSERepository)
        {
            _iFBNewsRepository = iFBNewsRepository;
            _sSERepository = sSERepository;
        }

        public async Task<List<SSE>> WebScrapeSSEAsync()
        {
            string apiUrl = "https://en.sse.net.cn/currentIndex?indexName=scfi";
            List<SSE> sseList = new List<SSE>();

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(apiUrl);
                    response.EnsureSuccessStatusCode();

                    string responseData = await response.Content.ReadAsStringAsync();

                    // Deserialize the JSON response into ApiResponse object using JsonConvert
                    ApiResponse apiResponse = JsonConvert.DeserializeObject<ApiResponse>(responseData);
                    Console.WriteLine(apiResponse);

                    // Check if the response data is not null and contains LineDataList
                    if (apiResponse?.SSEData?.SSELineDataList != null)
                    {
                        foreach (var lineData in apiResponse.SSEData.SSELineDataList)
                        {
                            // Print the currentContent and absolute values
                            if (lineData.CurrentContent.HasValue && lineData.Absolute.HasValue)
                            {
                                double currentContentRounded = Math.Round(lineData.CurrentContent.Value, 2);
                                double absoluteRounded = Math.Round(lineData.Absolute.Value, 1);

                                Console.WriteLine($"CurrentContent: {currentContentRounded}");
                                Console.WriteLine($"Absolute: {absoluteRounded}");

                                SSE sse = new SSE
                                {
                                    current_index = currentContentRounded.ToString(),
                                    gap_index = absoluteRounded.ToString(),
                                    last_update = DateTime.Now
                                };
                                // Add the SSE object to the list
                                sseList.Add(sse);
                            }
                        }
                    }
                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine("Request error: " + e.Message);
                }
                catch (JsonException e)
                {
                    Console.WriteLine("JSON parse error: " + e.Message);
                }
            }
            return sseList;
        }
              
     

        //Save to MongoDB Function
        //public async Task<SSE> WebScrapeSSEAsync()
        //{
        //    string apiUrl = "https://en.sse.net.cn/currentIndex?indexName=scfi";

        //    using (HttpClient client = new HttpClient())
        //    {
        //        try
        //        {
        //            HttpResponseMessage response = await client.GetAsync(apiUrl);
        //            response.EnsureSuccessStatusCode();

        //            using (Stream responseStream = await response.Content.ReadAsStreamAsync())
        //            {
        //                ApiResponse apiResponse = await JsonSerializer.DeserializeAsync<ApiResponse>(responseStream);

        //                // Check if the response data is not null and contains LineDataList
        //                if (apiResponse?.SSEData?.LineDataList != null)
        //                {
        //                    foreach (var lineData in apiResponse.SSEData.LineDataList)
        //                    {
        //                        // Print the currentContent and absolute values
        //                        if (lineData.CurrentContent.HasValue && lineData.Absolute.HasValue)
        //                        {
        //                            double currentContentRounded = Math.Round(lineData.CurrentContent.Value, 2);
        //                            double absoluteRounded = Math.Round(lineData.Absolute.Value, 1);

        //                            SSE sse = new SSE
        //                            {
        //                                current_index = currentContentRounded.ToString(),
        //                                gap_index = absoluteRounded.ToString()
        //                            };

        //                            // Return the SSE object
        //                            return sse;
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //        catch (HttpRequestException e)
        //        {
        //            Console.WriteLine("Request error: " + e.Message);
        //        }
        //        catch (JsonException e)
        //        {
        //            Console.WriteLine("JSON parse error: " + e.Message);
        //        }
        //    }

        //    // Return null if data is not found
        //    return null;
        //}



        //var browserFetcher = new BrowserFetcher();
        //    await browserFetcher.DownloadAsync();
        //    var browser = await Puppeteer.LaunchAsync(new LaunchOptions
        //    {
        //        Headless = true
        //    });
        //    var page = await browser.NewPageAsync();
        //    await page.GoToAsync("https://en.sse.net.cn/indices/scfinew.jsp");

        //    // Selectors for the last week index and current index
        //    string previousIndexSelector = "span.idx3";
        //    string currentIndexSelector = "span.idx4";
        //    string gapSelector = "span.idx5";

        //    // Get the current index
        //    await page.WaitForSelectorAsync(currentIndexSelector);
        //    var currentIndexElement = await page.QuerySelectorAsync(currentIndexSelector);
        //    var currentIndexContent = await page.EvaluateFunctionAsync<string>("e => e.innerText", currentIndexElement);

        //    // Get the last week index
        //    await page.WaitForSelectorAsync(previousIndexSelector);
        //    var lastWeekElement = await page.QuerySelectorAsync(previousIndexSelector);
        //    var lastWeekContent = await page.EvaluateFunctionAsync<string>("e => e.innerText", lastWeekElement);

        //    // Get the last week index
        //    await page.WaitForSelectorAsync(gapSelector);
        //    var gapElement = await page.QuerySelectorAsync(gapSelector);
        //    var gapContent = await page.EvaluateFunctionAsync<string>("e => e.innerText", gapElement);



        //    // Display the results
        //    Console.WriteLine($"Content from Website SSE, Current index: {currentIndexContent}");
        //    Console.WriteLine($"Content from Website SSE, Gap Last week index: {gapContent}");


        //    await browser.CloseAsync();

        //    var sse = _sSERepository.GetSSE();
        //    var isCreate = false;
        //    if (sse is null)
        //    {
        //        sse = new SSE();
        //        sse.Id = new Guid();
        //        isCreate = true;
        //    }
        //    sse.gap_index = gapContent;
        //    sse.current_index = currentIndexContent;
        //    sse.last_update = DateTime.UtcNow;

        //    if (isCreate)
        //    {
        //        _sSERepository.CreateSSE(sse);
        //        return;
        //    }
        //    _sSERepository.UpdateSSE(sse);


        public async Task<List<IFBNews>> WebScrapeIFBAsync()
        {
            string url = "https://ifb.com/en/resources/news";
            var httpClient = new HttpClient();
            var html = await httpClient.GetStringAsync(url);
            var htmlDocument = new HtmlDocument();
            htmlDocument.LoadHtml(html);

            // Select the nodes containing the desired data
            var headlines = htmlDocument.DocumentNode.SelectNodes("//div[contains(@class, 'card__content')]/h3[@class='arrow-link']");
            var descriptions = htmlDocument.DocumentNode.SelectNodes("//div[contains(@class, 'card__content')]/p");
            var links = htmlDocument.DocumentNode.SelectNodes("//li[contains(@class, 'card')]/a");
            var dates = htmlDocument.DocumentNode.SelectNodes("//div[contains(@class, 'card__content')]/time");

            // Create lists to hold the extracted data
            List<string> headlinesList = headlines?.Select(node => node.InnerText.Trim()).ToList() ?? new List<string>();
            List<string> descriptionsList = descriptions?.Select(node => node.InnerText.Trim()).ToList() ?? new List<string>();
            List<string> linksList = links?.Select(node => node.GetAttributeValue("href", string.Empty).Trim()).ToList() ?? new List<string>();
            List<DateTime> datesList = dates?.Select(node => DateTime.Parse(node.InnerText.Trim())).ToList() ?? new List<DateTime>();

            // Check if the lists are of the same length
            int itemCount = Math.Min(headlinesList.Count, Math.Min(descriptionsList.Count, linksList.Count));

            // Initialize a list to hold IFBNews objects
            List<IFBNews> ifbNewsList = new List<IFBNews>();

            // Extract the data and create IFBNews objects
            for (int i = 0; i < itemCount; i++)
            {
                var existingNews = await _iFBNewsRepository.GetIfbnewsByUrlAsync(linksList[i]);
                if (existingNews == null)
                {
                    var ifbNews = new IFBNews
                    {
                        Id = Guid.NewGuid(),
                        title = headlinesList[i],
                        description = descriptionsList[i],
                        url = linksList[i],
                        news_date = datesList[i]
                    };
                    ifbNewsList.Add(ifbNews);
                    //    _iFBNewsRepository.CreateIfbnews(ifbNews);
                }
                else
                    {
                        Console.WriteLine("Duplicate entry found. Skipping the article.");
                    }
                }

            // Return the list of IFBNews objects
            Console.WriteLine(ifbNewsList);
            return ifbNewsList;
        }

    }
}
