using Xunit;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;
using FluentAssertions;
using System.IO;
using System.Threading.Tasks;

public class SchemaTests : ApiBaseTest
{
    private JSchema LoadSchema(string path)
    {
        var schemaJson = File.ReadAllText(path);
        return JSchema.Parse(schemaJson);
    }

  
    [Fact]
    public async Task Validate_User_List_Schema()
    {
        var (_, content) = await GetAsync("api/users?page=1");

        var json = JObject.Parse(content);
        var schema = LoadSchema("schemas/user-list-schema.json");

        json.IsValid(schema, out IList<string> errors).Should().BeTrue(string.Join(",", errors));
    }

    [Fact]
    public async Task Validate_User_Detail_Schema()
    {
        var (_, content) = await GetAsync("api/users/2");

        var json = JObject.Parse(content);
        var schema = LoadSchema("schemas/user-schema.json");

        json.IsValid(schema, out IList<string> errors).Should().BeTrue(string.Join(",", errors));
    }

    
    [Fact]
    public async Task Validate_Create_User_Schema()
    {
        var request = new { name = "Binh", job = "Dev" };
        var jsonBody = Newtonsoft.Json.JsonConvert.SerializeObject(request);

        var response = await client.PostAsync("api/users",
            new StringContent(jsonBody, System.Text.Encoding.UTF8, "application/json"));

        var content = await response.Content.ReadAsStringAsync();

        var json = JObject.Parse(content);
        var schema = LoadSchema("schemas/create-user-schema.json");

        json.IsValid(schema, out IList<string> errors).Should().BeTrue(string.Join(",", errors));
    }
}