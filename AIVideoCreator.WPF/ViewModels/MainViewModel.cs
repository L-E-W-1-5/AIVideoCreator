using System;
using System.Net;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using AIVideoCreator.WPF.Models;
using AIVideoCreator.WPF.Services;
using System.Net.Http;


namespace AIVideoCreator.WPF.ViewModels
{


    public partial class MainViewModel : ObservableObject
    {

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(GenerateVideoCommand))]
        private string _videoTitle = string.Empty;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(GenerateVideoCommand))]
        private bool _isGenerating;

        [ObservableProperty]
        private GenerationStatus _generationStatus = AIVideoCreator.WPF.Models.GenerationStatus.Idle;

        [ObservableProperty]
        private string _generationMessage = "Enter a title to get started.";

        [ObservableProperty]
        private Guid? _generationId;




        public AsyncRelayCommand GenerateVideoCommand { get; }

        private CancellationTokenSource? _generationCancellationTokenSource;

        private readonly IVideoService _videoService;



        public MainViewModel(IVideoService videoService)
        {

            _videoService = videoService;

            GenerateVideoCommand = new AsyncRelayCommand(GenerateVideo, CanGenerateVideo);

        }


        private async Task GenerateVideo()
        {

            _generationCancellationTokenSource = new CancellationTokenSource();

            IsGenerating = true;

            GenerationStatus = GenerationStatus.Generating;

            try
            {

                var result = await _videoService.GenerateVideoAsync(
                    VideoTitle,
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

                if(ex.StatusCode == HttpStatusCode.BadRequest)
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


        private bool CanGenerateVideo()
        {

            return !string.IsNullOrWhiteSpace(VideoTitle)
                && !IsGenerating;
        }


        private async Task PollGenerationStatus()
        {
            if(GenerationId == null)
            {
                return;
            }

            var cancellationToken = _generationCancellationTokenSource!.Token;


            while(GenerationStatus == GenerationStatus.Generating)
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

                        if(result == null && retries < maxRetries)
                        {

                            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
                        }

                    }
                    catch (HttpRequestException ex)
                    {

                        if (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            GenerationStatus = GenerationStatus.Failed;

                            GenerationMessage = "Could not find the generation job.";

                            return;
                        }

                        if (retries >= maxRetries)
                        {
                            throw;
                        }

                        await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
                
                    }            

                }

                if(result == null)
                {
                    GenerationStatus = GenerationStatus.Failed;

                    GenerationMessage = "The API returned a null response";

                    return;
                }

                GenerationMessage = result.Message;

                AssignGenerationStatus(result.Status);

                if (GenerationStatus == GenerationStatus.Generating)
                {
                    await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
                }
            }

            
        }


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
