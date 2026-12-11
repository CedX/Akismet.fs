#r "nuget: Belin.Akismet.FSharp"
open Belin.Akismet

// Submits ham to the Akismet service.
async {
  let author = Author("192.168.123.456", UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/159.0.0.0 Safari/537.36")
  let comment = Comment(author, Content = "I'm testing out the Service API.")

  use client = new Client("123YourAPIKey", Blog "https://www.yourblog.com")
  match! client.AsyncSubmitHam comment with
  | Ok () -> printn "The comment was successfully submitted as ham."
  | Error error -> printn $"An error occurred: {error.Message}"
}
