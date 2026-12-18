using System;
using System.Net;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using AIVideoCreator.WPF.Models;
using AIVideoCreator.WPF.Services;
using System.Net.Http;
using System.Collections.Generic;
using AIVideoCreator.Contracts;


namespace AIVideoCreator.WPF.ViewModels
{


    public partial class MainViewModel : ObservableObject
    {

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(GenerateScriptCommand))]
        private string _videoTitle = string.Empty;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(GenerateScriptCommand))]
        private string _topic = string.Empty;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(GenerateScriptCommand))]
        private string _description = string.Empty;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(GenerateScriptCommand))]
        private string _selectedDuration = "2 minutes";

        public List<string> DurationOptions { get; } =
        [
            "30 seconds",
            "1 minute",
            "2 minutes",
            "3 minutes",
            "5 minutes"
        ];

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(GenerateScriptCommand))]
        private string _selectedVisualStyle = "Cinematic";

        public List<string> VisualStyleOptions { get; } =
        [
            "Realistic",
            "Cinematic",
            "Animated",
            "Cartoon",
            "Documentary",
            "3D Render"
        ];

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(GenerateScriptCommand))]
        private string _selectedNarrationLanguage = "English";

        public List<string> NarrationLanguageOptions { get; } =
        [
            "English",
            "Spanish",
            "French",
            "German",
            "Italian",
            "Polish",
            "Portuguese"
        ];

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(GenerateScriptCommand))]
        private string _selectedNarrationVoice = "Male-Natural";

        public List<string> NarrationVoiceOptions { get; } =
        [
            "Male-Natural",
            "Male-Energetic",
            "Female-Natural",
            "Female-Energetic"
        ];

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(GenerateScriptCommand))]
        private bool _isGenerating;

        [ObservableProperty]
        private GenerationStatus _generationStatus = AIVideoCreator.WPF.Models.GenerationStatus.Idle;

        [ObservableProperty]
        private string _generationMessage = "Enter a title to get started.";

        [ObservableProperty]
        private Guid? _generationId;




        public AsyncRelayCommand GenerateScriptCommand { get; }

        private CancellationTokenSource? _generationCancellationTokenSource;

        private readonly IVideoService _videoService;



        public MainViewModel(IVideoService videoService)
        {

            _videoService = videoService;

            GenerateScriptCommand = new AsyncRelayCommand(GenerateScript, CanGenerateScript);

        }


        private bool CanGenerateScript()
        {
            if(string.IsNullOrWhiteSpace(VideoTitle) && string.IsNullOrWhiteSpace(Topic) && string.IsNullOrWhiteSpace(Description))
            {
                GenerationMessage = "Fill in the script generation form to continue to script generation";
            }
            else if (string.IsNullOrWhiteSpace(VideoTitle))
            {
                GenerationMessage = "A title must be entered to continue to script generation";
            }

            else if (string.IsNullOrWhiteSpace(Topic))
            {
                GenerationMessage = "A topic must be entered to continue to script generation";
            }
            else if (string.IsNullOrWhiteSpace(Description))
            {
                GenerationMessage = "A description must be entered to continue to script generation";
            }
            else
            {
                GenerationMessage = "A script can now be generated";
            }


            return 
                !string.IsNullOrWhiteSpace(VideoTitle) &&
                !string.IsNullOrWhiteSpace(Topic) &&
                !string.IsNullOrWhiteSpace(Description) &&
                !string.IsNullOrWhiteSpace(SelectedDuration) &&
                !string.IsNullOrWhiteSpace(SelectedVisualStyle) &&
                !string.IsNullOrWhiteSpace(SelectedNarrationLanguage) &&
                !string.IsNullOrWhiteSpace(SelectedNarrationVoice) &&
                !IsGenerating;
        }


        /// <summary>
        /// Starts video generation and polls for the generation result.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation.</returns>
        private async Task GenerateScript()
        {

            var request = new GenerateScriptRequest
            {
                Title = VideoTitle,
                Topic = Topic,
                Description = Description,
                Duration = SelectedDuration,
                VisualStyle = SelectedVisualStyle,
                NarrationLanguage = SelectedNarrationLanguage,
                NarrationVoice = SelectedNarrationVoice
            };

            _generationCancellationTokenSource = new CancellationTokenSource();

            IsGenerating = true;

            GenerationStatus = GenerationStatus.Generating;

            try
            {

                var result = await _videoService.GenerateScriptAsync(
                    request,
                    _generationCancellationTokenSource.Token
                    );

                GenerationMessage = result.Message;

                GenerationId = result.GenerationId;

                await PollGenerationStatus();

            }
            catch (OperationCanceledException)
            {

                GenerationMessage = "Stopped waiting for the generation result.";

                GenerationStatus = GenerationStatus.Cancelled;

            }
            catch (HttpRequestException ex)
            {

                if (ex.StatusCode == HttpStatusCode.BadRequest)
                {
                    GenerationMessage = $"Invalid request: {ex.Message}";
                }
                else if (ex.StatusCode == HttpStatusCode.InternalServerError)
                {
                    GenerationMessage = $"Something went wrong on the server. Please try again later";
                }
                else
                {
                    GenerationMessage = $"Error: {ex.Message}";
                }

                GenerationStatus = GenerationStatus.Failed;

            }
            finally
            {

                _generationCancellationTokenSource?.Dispose();

                _generationCancellationTokenSource = null;

                IsGenerating = false;

            }

        }


        /// <summary>
        /// Polls the generation service until the generation completes or fails.
        /// </summary>
        /// <returns>A task that represents the asynchronous polling operation.</returns>
        /// <exception cref="HttpRequestException">Thrown when the generation job cannot be found or the status cannot be retrieved after multiple attempts.</exception>
        private async Task PollGenerationStatus()
        {
            if (GenerationId == null)
            {
                return;
            }

            var cancellationToken = _generationCancellationTokenSource!.Token;


            while (GenerationStatus == GenerationStatus.Generating)
            {

                AIVideoCreator.WPF.Models.GenerateVideoResponse? result = null;

                int maxRetries = 3;

                int retries = 0;


                while (retries < maxRetries && result == null)
                {

                    try
                    {
                        retries++;

                        result = await _videoService.GetGenerationStatusAsync(
                        GenerationId.Value,
                        cancellationToken
                        );

                    }
                    catch (HttpRequestException ex)
                    {

                        if (ex.StatusCode == HttpStatusCode.NotFound)
                        {
                            GenerationStatus = GenerationStatus.Failed;

                            GenerationMessage = "Could not find the generation job.";

                            return;
                        }

                        if (retries >= maxRetries)
                        {
                            throw;
                        }

                        Console.WriteLine($"exception caught: {ex.Message}. Retries: {retries}/{maxRetries}.");

                        await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

                    }

                }

                if (result == null)
                {
                    throw new HttpRequestException(
                        "Unable to retrieve the generation status after multiple attempts."
                    );
                }

                GenerationMessage = result.Message;

                AssignGenerationStatus(result.Status);

                if (GenerationStatus == GenerationStatus.Generating)
                {
                    await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
                }

            }
        }


        /// <summary>
        /// Maps a generation status string to the corresponding generation status.
        /// </summary>
        /// <remarks>Unrecognized status values set the generation status to failed and record an
        /// unknown-status message.</remarks>
        /// <param name="status">The generation status string to assign.</param>
        private void AssignGenerationStatus(string status)
        {
            switch (status)
            {
                case "Pending":
                case "Processing":
                    GenerationStatus = GenerationStatus.Generating;
                    break;

                case "Completed":
                    GenerationStatus = GenerationStatus.Completed;
                    break;

                case "Failed":
                    GenerationStatus = GenerationStatus.Failed;
                    break;

                case "Cancelled":
                    GenerationStatus = GenerationStatus.Cancelled;
                    break;

                default:
                    GenerationStatus = GenerationStatus.Failed;
                    GenerationMessage = $"Unknown generation status: {status}";
                    break;
            }
        }  

    }
}
