# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Transpro is a WPF application for document transcription and image processing, specifically designed for historical document analysis. The application performs document segmentation, binarization, and transcription with support for PAGE XML format.

## Build Commands

- **Build**: Use Visual Studio or `msbuild Transpro.sln` from the root directory
- **Debug Configuration**: `msbuild Transpro.sln -p:Configuration=Debug`
- **Release Configuration**: `msbuild Transpro.sln -p:Configuration=Release`
- **Clean**: `msbuild Transpro.sln -t:Clean`

## Architecture

### Core Components

- **MainWindow**: Primary WPF window (`MainWindow.xaml/cs`) with MetroWindow styling
- **MainWindowModel**: Central ViewModel managing application state and data binding
- **Models/**: Core data structures including `WordInfo`, `RegionInfo`, `LineInfo`, `TranscriptionInfo`
- **Segmentation/**: Document analysis algorithms including XYCut, ARLSA, and morphology-based segmentation
- **Binarization/**: Image preprocessing with GPP (Global Parametric Preprocessing)
- **PAGE/**: PAGE XML format support with multiple schema versions (2009, 2013, 2018)

### Key Technologies

- **Framework**: .NET Framework 4.7.2 with WPF
- **Computer Vision**: Emgu.CV (OpenCV wrapper) for image processing
- **UI Framework**: MahApps.Metro with Material Design themes
- **Data**: Newtonsoft.Json for serialization

### Image Processing Pipeline

1. **Image Loading**: Supports various image formats via Emgu.CV
2. **Binarization**: GPP algorithm converts images to binary format
3. **Segmentation**: XYCut algorithm identifies text regions and lines
4. **Region Analysis**: ARLSA and morphology-based methods for detailed analysis
5. **Export**: PAGE XML format output with multiple schema versions

### Project Structure

- `/transpro/` - Main application source code
  - `/Adorners/` - WPF adorners for UI interaction
  - `/Binarization/` - Image binarization algorithms  
  - `/Models/` - Data models and structures
  - `/PAGE/` - PAGE XML format handlers
  - `/Segmentation/` - Document segmentation algorithms
  - `/ViewModels/` - MVVM view models
  - `/Resources/` - XAML resource dictionaries
- `/collections/` - Sample data and test collections
- `/documentation/` - Project documentation and examples

### State Management

The application uses a centralized state system with `Structures CurrentState` managing the document processing pipeline and `MainWindowModel` handling UI data binding.

### Deployment

The application is configured for ClickOnce deployment with manifest signing. Native OpenCV DLLs are included for both x86 and x64 architectures.