# Performance-Metrics-Samples-for-.NET-MAUI-ImageEditor
This repository provides a quick-start example to analyze the loading performance of Syncfusion® .NET MAUI ImageEditor. It includes three buttons to load images different resolution: 250 KB, 2 MB, and 3 MB, respectively. Upon loading the image, a timer starts and records the elapsed time once the image is rendered. This example allows you to understand the time taken to load images of different resolution in .NET MAUI ImageEditor.

## Steps to Run the Demo
**Step 1**: Clone or download the `dot_net_MAUI_ImageEditor_Performance_Analysis` repository. 

**Step 2**: Open the solution in your preferred IDE. 

**Step 3**: Build and run the project. 

**Step 4**: Click on the buttons (Low Image, Medium Image, High Image) to load an image.
> Each button loads a predefined image with a different file size into the SfImageEditor. When an image is selected, a timer starts before calling the image loading API and stops once the image is rendered in the editor. This allows you to measure and compare the loading performance of the ImageEditor for different image sizes.

**Step 5**: Observe the elapsed time displayed in the label once the image is rendered in the ImageEditor.

## Output

## Sample results
| Data Size | Time Taken (ms) |
|-----------|-----------------|
| Low Image       | 77.56           |
| Medium Image       | 114.06           |
| High Image      | 680.46           |

### Specifications
| | |
|-----------|-----------------|
| .NET version               | .NET 11.0        |
| Syncfusion ImageEditor version  | 35.2.12          |
| RAM      | 16 GB        |

### Guidelines to Optimize Performance in Syncfusion® .NET MAUI ImageEditor

1. **Use appropriately sized images**
    - Description: Loading images with dimensions significantly larger than the display area increases memory usage and processing time.
    - Benefit: Improves image loading performance and reduces memory consumption.
    
2. **Avoid loading multiple large images simultaneously**
    - Description: Loading or switching between several high-resolution images at the same time may increase resource usage.
    - Benefit: Provides a smoother user experience and improves responsiveness.

3. **Dispose unused image resources**
    - Description: Release image resources that are no longer required before loading another image.
    - Benefit: Helps reduce memory pressure, especially when working with high-resolution images.

By following these recommendations, you can achieve optimal image loading performance when using the Syncfusion® .NET MAUI ImageEditor.

## Troubleshooting

### Path Too Long Exception

If you are facing a "Path too long" exception when building this example project, close Visual Studio and rename the repository to a shorter name before building the project.