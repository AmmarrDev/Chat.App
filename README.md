# FlightBookingBot — Real-time Chat Application

A real-time chat application built with ASP.NET Core 8, WebSocket, and Google Dialogflow ES. Users interact with a flight booking bot through a chat interface. Messages are sent via WebSocket to the server, which forwards them to Dialogflow ES via REST API and returns the bot's response in real-time.

---

## Architecture
---

## Tech Stack
- **Frontend:** HTML, CSS, Vanilla JavaScript
- **Backend:** ASP.NET Core 8
- **Real-time:** WebSocket (built-in ASP.NET Core middleware)
- **NLP:** Nuget Package Google Dialogflow ES

---

## Prerequisites
- .NET 8 SDK
- Google Cloud Project with Dialogflow ES Agent
- Service Account JSON key (Dialogflow API permissions)

---

## Setup & Run

**1. Clone the repo**
```bash
git clone https://github.com/AmmarrDev/Chat.App
```

**2. Add credentials** — Place your service account file in project root:
**3. Update `appsettings.json`**
```json
{
  "Dialogflow": {
    "ProjectId": "flightbookingbot-lfrs",
    "CredentialsPath": "service-account.json",
    "LanguageCode": "en"
  }
}
```

**4. Run**
```bash
dotnet run
```
Open browser → `https://localhost:7069`

---

## REST API

`POST /api/bot/message`

```json
// Request
{ "message": "I need to book a flight", "sessionId": "tcea40055-dd6a-46d2-b8b0-e58ab7ea21ec" }

// Response
{ "reply": "Where are you flying from, and where would you like to go?", "sessionId": "tcea40055-dd6a-46d2-b8b0-e58ab7ea21ec" }
```

---

## Conversational Flow

| Step | User Says                 | Bot Replies                                              |
| ---- | ------------------------- | -------------------------------------------------------- |
| 1    | "I need to book a flight" | "Where are you flying from?"                             |
| 2    | "From London to Calgary"  | "How many passengers and which class?"                   |
| 3    | "One passenger economy"   | "Let me confirm: London to Calgary, 1 economy. Correct?" |
| 4    | "Yes that's right"        | "Great! Searching best flights for you."                 |

---

## Project Structure
> ⚠️ `service-account.json` is gitignored - you can get it by extracting the zip package.
