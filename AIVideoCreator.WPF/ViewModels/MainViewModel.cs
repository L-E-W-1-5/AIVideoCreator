using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;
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
        private string _welcomeMessage = "Welcome to your AI Video Creator";

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(GenerateVideoCommand))]
        private string _videoTitle = string.Empty;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(GenerateVideoCommand))]
        private bool _isGenerating;

        [ObservableProperty]
        private GenerationStatus _generationStatus = AIVideoCreator.WPF.Models.GenerationStatus.Idle;



        partial void OnVideoTitleChanged(string value)
        {
            WelcomeMessage = string.IsNullOrWhiteSpace(value)
                ? "Welcome to AI Video Creator"
                : $"Creating a video about: {value}";
        }

        public ObservableCollection<Project> Projects { get; set; } =
        [
            new Project { Name = "Project 1"},
            new Project { Name = "Project 2"},
            new Project { Name = "Project 3"}
        ];

        public RelayCommand DashboardCommand { get; }

        public RelayCommand AddProjectCommand { get; }

        public RelayCommand RemoveProjectCommand { get; }

        public RelayCommand CancelGenerationCommand { get; }

        public AsyncRelayCommand GenerateVideoCommand { get; }

        private int _counter = 1;

        private CancellationTokenSource? _generationCancellationTokenSource;

        private readonly IVideoService _videoService;



        public MainViewModel(IVideoService videoService)
        {

            _videoService = videoService;

            CancelGenerationCommand = new RelayCommand(CancelGeneration);

            DashboardCommand = new RelayCommand(() =>
            {
                WelcomeMessage = "Dashboard Clicked!";
            });

            AddProjectCommand = new RelayCommand(AddProject, CanAddProject);

            RemoveProjectCommand = new RelayCommand(RemoveProject, CanRemoveProject);

            GenerateVideoCommand = new AsyncRelayCommand(GenerateVideo, CanGenerateVideo);

        }


        private void CancelGeneration()
        {

            _generationCancellationTokenSource?.Cancel();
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

                WelcomeMessage = $"ID: {result.GenerationId}\n" +
                                 $"Status: {result.Status}\n" +
                                 $"Message: {result.Message}";

                GenerationStatus = GenerationStatus.Completed;

            }
            catch (OperationCanceledException)
            {

                WelcomeMessage = "Video generation was cancelled.";

                GenerationStatus = GenerationStatus.Cancelled;

            }
            catch (HttpRequestException ex)
            {

                if(ex.StatusCode == HttpStatusCode.BadRequest)
                {
                    WelcomeMessage = $"Invalid request: {ex.Message}";
                }
                else if (ex.StatusCode == HttpStatusCode.InternalServerError)
                {
                    WelcomeMessage = $"Something went wrong on the server. Please try again later";
                }
                else
                {
                    WelcomeMessage = $"Error: {ex.Message}";
                }

                GenerationStatus = GenerationStatus.Failed;

            }
            finally
            {

                _generationCancellationTokenSource.Dispose();

                _generationCancellationTokenSource = null;

                IsGenerating = false;

            }

        }


        private bool CanGenerateVideo()
        {

            return !string.IsNullOrWhiteSpace(VideoTitle)
                && !IsGenerating;
        }


        private void RemoveProject()
        {

            Projects.RemoveAt(Projects.Count - 1);

            _counter--;

            AddProjectCommand.NotifyCanExecuteChanged();

            RemoveProjectCommand.NotifyCanExecuteChanged();
        }


        private bool CanRemoveProject()
        {

            return Projects.Count > 0;
        }


        private void AddProject()
        {

            Projects.Add(new Project { Name = $"New Project {_counter}" });

            _counter++;

            AddProjectCommand.NotifyCanExecuteChanged();

            RemoveProjectCommand.NotifyCanExecuteChanged();
        }


        private bool CanAddProject()
        {

            return Projects.Count < 7;
        }
    
    }
}
