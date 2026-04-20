# AI Secure Notes & File Encryption CLI Tool with Reminder System

A comprehensive C# console application that provides secure note-taking, file encryption/decryption, AI-powered features, and reminder system.

## Features

- **Secure Notes Management**: Create, view, search, delete, and mark notes as complete
- **End-to-End Encryption**: AES-256 encryption for notes content with PBKDF2 key derivation
- **File Encryption**: Encrypt/decrypt any file with strong AES encryption
- **AI Integration**: Powered by Groq API for note generation, summarization, smart search, and enhancement
- **Reminder System**: Set and manage reminders with background scheduler alerts
- **JSON Storage**: Persistent data storage using JSON files

- ## 🎥 Demo Video

[![Demo Video](https://img.youtube.com/vi/_fTfs_yP6TQ/0.jpg)](https://youtu.be/_fTfs_yP6TQ?feature=shared)

> Click the thumbnail above to watch the full demo!

## Concepts and Technologies Used

### Core Technologies
- **C# .NET 8.0**: Modern C# with implicit usings, nullable reference types, and async/await
- **Console Application**: Interactive CLI with colored output and menu-driven interface

### Security & Encryption
- **AES-256-CBC**: Symmetric encryption for data protection
- **PBKDF2**: Password-based key derivation with 100,000 iterations for strong key generation
- **Salt & IV**: Cryptographically secure random salt and initialization vectors
- **Secure Password Input**: Masked password input using Console.ReadKey()

### Data Management
- **Newtonsoft.Json**: JSON serialization/deserialization for data persistence
- **File I/O**: Safe file operations with error handling and directory creation
- **LINQ**: Query operations on collections for searching and filtering

### AI Integration
- **HTTP Client**: REST API calls to Groq API using HttpClient
- **Asynchronous Programming**: Async methods for non-blocking AI operations
- **JSON API Communication**: Structured API requests and responses

### System Features
- **Background Threading**: Timer-based reminder scheduler running every 60 seconds
- **Event-Driven Alerts**: Console notifications with sound alerts for reminders
- **DateTime Parsing**: Robust date/time handling with validation

### Architecture Patterns
- **Service Layer**: Separated services (Notes, Encryption, AI, Reminders)
- **Helper Classes**: Static utility classes for file operations
- **Model Classes**: Strongly-typed data models
- **Dependency Injection**: Service instantiation and management

## Prerequisites

- .NET 8.0 SDK
- Internet connection for AI features
- Groq API key (free from https://console.groq.com)

## Installation and Setup

1. **Clone the repository:**
   ```bash
   git clone https://github.com/Mair-cpu/AI-Secure-Notes-File-Encryption-CLI-Tool-with-Reminder-System.git
   cd AI-Secure-Notes-File-Encryption-CLI-Tool-with-Reminder-System
   ```

2. **Build the project:**
   ```bash
   dotnet build
   ```

3. **Run the application:**
   ```bash
   dotnet run
   ```

## Usage

### First Time Setup
1. Launch the application
2. Choose option 16 to set your Groq API key
3. Get a free API key from https://console.groq.com

### Main Features

#### Notes Management
- **Add Note (3)**: Create new notes with optional encryption
- **View All Notes (4)**: Display all notes with metadata
- **View Decrypted Note (5)**: Access encrypted note content
- **Search Notes (6)**: Find notes by title or content
- **Delete Note (7)**: Remove notes permanently
- **Mark Complete (8)**: Mark notes as completed

#### File Encryption
- **Encrypt File (1)**: Encrypt any file with password protection
- **Decrypt File (2)**: Decrypt .enc files back to original

#### Reminders
- **Set Reminder (9)**: Schedule alerts for notes
- **View Reminders (10)**: See all scheduled reminders
- **Remove Reminder (11)**: Cancel scheduled reminders

#### AI Features
- **Generate Note (12)**: AI creates notes from topics
- **Summarize Note (13)**: AI summarizes existing notes
- **Smart Search (14)**: AI-powered search across notes
- **Enhance Note (15)**: AI improves note clarity and detail

### Data Storage
- Notes are stored in `Storage/notes.json`
- API key is stored locally in `ai_key.txt` (not committed to repo)
- Encrypted files have `.enc` extension

## Security Notes

- All encryption uses AES-256 with PBKDF2 key derivation
- API keys are stored locally and excluded from version control
- Encrypted content is Base64 encoded for JSON storage
- Passwords are never stored, only used for key derivation

## API Integration

The application integrates with Groq's LLaMA 3.3 70B model for AI features:
- Note generation and enhancement
- Content summarization
- Intelligent search capabilities

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## License

This project is open source. Please respect security best practices when using encryption features.
