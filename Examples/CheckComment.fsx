#r "nuget: Belin.Akismet.FSharp"
open Belin.Akismet
open System
open System.Text

// Checks a comment against the Akismet service.
async {
  let author = Author(
    "192.168.123.456",
    Email = "john.doe@domain.com",
    Name = "John Doe",
    Role = "guest",
    UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/159.0.0.0 Safari/537.36"
  )

  let comment = Comment(
    author,
    Content = "A user comment.",
    Date = Some DateTime.Now,
    Referrer = Some (Uri "https://github.com/CedX/Akismet.fs"),
    Type = CommentType.ContactForm
  )

  let blog = Blog("https://www.yourblog.com", Charset = Some Encoding.UTF8, Languages = ["fr"])
  use client = new Client("123YourAPIKey", blog)

  match! client.AsyncCheckComment comment with
  | Ok Ham -> printn "The comment is ham."
  | Ok Spam | Ok PervasiveSpam -> printn "The comment is spam."
  | Error error -> printn $"An error occurred: {error.Message}"
}
