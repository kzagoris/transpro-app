**Transpro Toolkit for Ground Truth Images**

For the needs of transcribing the Byzantine text of the Eparch, an application was created that helps us correlate the manuscript text with the transcription text. The "***Transpro***" tool can identify text at page, line, and word level, with the ability to export a PAGE.xml file from which we obtain all the information we need for further processing. Below, the format of this specific file will be analyzed in detail.

*"Transpro": the application*

In this section, the application will be described in detail and how it can transcribe the Byzantine text of the Eparch using four different methodologies.

Figure 1 presents the initial frame of the tool.

![](Transpro_gr_files/image001.png)

*Figure 1. Initial Display of the Tool*

The user has the ability to load images for creating ground-truth images through the icon
![](Transpro_gr_files/image002.png)Figure 2.

![](Transpro_gr_files/image003.png)

*Figure 2. Loading the image database for ground truth creation.*

The data folder contains the document images as well as corresponding files used by the program that contain information about their segmentation and transcription.

Figure 3 presents the initial state of the process. The purpose of the application is to correlate the words from the right with the original image, placing them in separate bounding boxes. The final result of a successful text transcription should have the form shown in Figure 4.

![](Transpro_gr_files/image004.png)

*Figure 3. The initial stage of the segmentation process. On the left, the original image with the text and on the right the transcription text.*

![](Transpro_gr_files/image005.png)

*Figure 4. Final successful transcription of the text*

To achieve this goal, the program first identifies the coordinates of words in the document image in rectangular form (as shown in Figure 4) using an innovative parameterization of the well-known X-Y Cut algorithm[^1] called Staged XY-Cut. Finally, when the word rectangles are identified, an innovative algorithm is used to match the segmented words with those of the transcribed text.

The Staged XY-Cut is based on introducing feedback at various stages of the method, not only from the user but also from the simple available text, aiming to optimize the success of the final result.

It is inspired by the observation that the time required for a user to produce a fully successful segmented document is less than automatically applying the X-Y Cut method and subsequently correcting the result by the user.

In detail, the Staged XY-Cut consists of three different stages:

(i) Region Detection
(ii) Lines Detection
(iii) Words Detection

The detailed description of each stage of the method follows.

*Region Detection*. In the first stage, the user confirms the main frame that encloses all the text of the page as shown in Figure 5.

![](Transpro_gr_files/image006.png)

*Figure 5. Definition of the text region by the user.*

Initially, the text frame is dynamically calculated using the binary form of the document image through the binary algorithm[^2] and applying a connecting component filtering to it to identify the document's foreground. The document's foreground corresponds to the text it contains. The result of the above process is suggested to the user, who has the ability to correct the result.

*Lines Detection*. Once the user confirms the previous step, the lines contained within it are calculated. This is achieved using the histogram of the vertical projection of the binary image of the text contained within the frame, as shown in Figure 6.

  --------------------------------------------------------------------------------------------------------
  ![](Transpro_gr_files/image007.png)921259842519685in"}                       height="4.921259842519685in"}
  --------------------------------------------------- ----------------------------------------------------
  *Figure 6. The binary form of the text in the frame 
  selected by the user (left) and its vertical   
  projection (right).*                               

  --------------------------------------------------------------------------------------------------------

As clearly shown in Figure 6, the local peaks of the histogram correspond to the text lines. To successfully separate the lines, statistical data from the given transcribed text is used. If the text contains $\lambda$ lines and the frame height is $\Pi_{height}$, then we expect the local maxima to be at intervals of $\frac{\Pi_{height}}{\lambda}$. When the local maxima are identified, to calculate the line rectangles we identify the local minima between two local maxima. Finally, the result is presented to the user (Figure 7) where there is the possibility of correcting errors.

![](Transpro_gr_files/image009.png)

*Figure 7. The result of line detection is presented to the user for correction*

*Words Detection*. In the next step, the words contained in each line are calculated. This is achieved using the histogram of the horizontal projection of the binary form of each line as shown in Figure 8.

![](Transpro_gr_files/image010.png)

*Figure 8. The binary form of a line (top) and the histogram of its horizontal projection (bottom).*

Correspondingly, local maxima define the characters while local minima characterize the space between characters. The problem is now transformed into identifying which local minima determine the separation of words. To achieve this goal, the transcribed text is used. Let the text contain κ characters and the line length be $\mu$, then we expect the local maxima to be approximately at intervals of $\frac{\mu}{\kappa}$. Also, there is information about the number of characters (and by extension the local maxima contained in each word). Based on this information, the local minima that define the distances between words are calculated.

![](Transpro_gr_files/image011.png)

*Figure 9. The result of estimating the local minima that define the word change.*

![](Transpro_gr_files/image012.png)

D) As in every step, here too we must confirm these spaces as shown below.

![](Transpro_gr_files/image013.png)

By confirming the spaces, we reach the final stage, which concerns the recognition of text by words as shown below.

![](Transpro_gr_files/image014.png)

At this stage, we should make a final check between the words. Several correction cases can be identified, such as merging two words into one bounding box, failure to detect a word, correcting the size of bounding boxes if one falls within another. For each of the above cases, there are relevant illustrations below.

*[Word Merging:]{.underline}*

![](Transpro_gr_files/image015.png)
![](Transpro_gr_files/image016.png)case, the application has merged the two words into one. Before exporting the final PAGE.xml, such cases should be corrected.

For this, we can shrink the frame to the size of one word with the help of the icon from the toolbar, we can add another bounding box and place it on the second word, thus defining it as well.

*[Failure to detect a word]{.underline}*

![](Transpro_gr_files/image017.png)

In the above case, the application could not recognize the word "kyr" resulting in the need to add, as in the first case, an additional bounding box.

*[Bounding box size]{.underline}*

![](Transpro_gr_files/image018.png)

In the above case, the frame around the word "michael" has coincided with that of the word "[kyr]{.mark}". To correct the above problem, we should modify the frame of the second word so that they are separate.

![](Transpro_gr_files/image019.png)that some words have blue and others green color. In the first case, we have words that have not been finalized yet, while in the other we have found the final position of this word. We can declare this from the toolbar and the icon

The toolbar also includes:

![](Transpro_gr_files/image020.png)

![](Transpro_gr_files/image021.png)
delete bounding box

After we have finalized all the words on the page, we begin the text transcription. The icons we will use in order are:

![](Transpro_gr_files/image022.png)

![](Transpro_gr_files/image023.png)

: By activating this icon, we can see the text words within the corresponding bounding boxes.

For text transcription, initially by pressing the first icon, we connect the text from the left part of the image with the corresponding bounding boxes.

The algorithm that connects the text words with the word-bounding boxes is initially based on defining a coordinate system for each, which defines the position of the word in the text.

For bounding boxes, these are the coordinates (x,y) of the pixel located at the center of its rectangle, while the origin of its coordinates is defined from the beginning of the *Region* in which it is contained.

Similarly, for text, the position of the word (x,y) is defined as the y-axis being the line on which it is located and the x-axis being the position of the character from the beginning of the line to the character in the middle of the word. The following images present examples of the two coordinate systems.

![](Transpro_gr_files/image024.png)(Transpro_gr_files/image025.png)
height="2.6458333333333335in"}

To be able to compare the coordinates of word-bounding boxes with those of the text words, we transform both different coordinate systems into a common unit coordinate system with origin at the *middle center* defined by the word-bounding and text words.

If we define the coordinates of the centers of the bounding boxes as $({CB}_{x,}{CB}_{y})$ then the middle center defined by the bounding boxes is:

$$ \left( {CB}_{x}^{'},{CB}_{y}^{'} \right) = \left( \frac{\sum_{i = 1}^{k}{CB}_{x}^{i}}{k},\frac{\sum_{i = 1}^{k}{CB}_{y}^{i}}{k} \right)
$$


Where $\left( {CB}_{x}^{'},{CB}_{y}^{'} \right)$ is the new center of the unit coordinate system, k is the total number of bounding boxes, ${CB}_{x}^{i}$ is the x coordinate of the i-th CB and correspondingly ${CB}_{y}^{i}$ is the y coordinate of the i-th CB.

Then to calculate the new coordinates of the centers of the Bounding Boxes in the unit system, the average distance of all centers from the new center $\left( {CB}_{x}^{'},{CB}_{y}^{'} \right)$ is calculated:

$$ \left( D_{x},D_{y} \right) = \left( \frac{\sum_{i = 1}^{k}\left| {CB}_{x}^{i} - {CB}_{x}^{'} \right|}{k},\frac{\sum_{i = 1}^{k}\left| {{CB}_{y}^{i} - CB}_{y}^{'} \right|}{k} \right)
$$


So now the new coordinates of the now normalized Bounding Boxes in the unit coordinate system are defined as:

$$ \left( {CB}_{x}^{i_{new}},{CB}_{y}^{i_{new}} \right) = \left( \frac{{CB}_{x}^{i} - {CB}_{x}^{'}}{D_{x}},\frac{{CB}_{y}^{i} - {CB}_{y}^{'}}{D_{y}} \right)
$$


We follow the same process for the centers of words in the transcribed text. Now, the coordinates of the word centers are directly comparable with those of the bounding boxes. Therefore, for each word in the transcribed text, we find its L1 (Manhattan) distance from the normalized centers of the bounding boxes $\left( {CB}_{x}^{i_{new}},{CB}_{y}^{i_{new}} \right)$ and select that it is represented by the bounding box that has the smallest distance.

At this stage, we can correct possible errors that may have occurred during matching, such as the absence of a space in the text resulting in two words being transcribed in one bounding box and confusing all the remaining matching. In this case, the solution would be to manually place a space in the text and re-match the words.

An easy way to see the text inside each bounding box or not is with the "text overlay" button which automatically does this job by activating it or not.

The final form should be:

![](Transpro_gr_files/image026.png)

When we are satisfied with the result, we save what we have done as shown below.

![](Transpro_gr_files/image027.png)

There are two ways to export the PAGE.xml file.

1) To export PAGE.xml for each sheet separately:

![](Transpro_gr_files/image028.png)

2) To export PAGE.xml for the entire collection:

![](Transpro_gr_files/image029.png)

**PAGE.xml files**

For each of the images we initially imported into the application, we should have one PAGE.xml file. In this case, for the Eparch we have 120 pages of text, therefore 120 PAGE.xml files. These files have the format we see below:

![](Transpro_gr_files/image030.png)

These files include information (coordinates/text content) for each bounding box created during the text recognition and transcription process. This data is grouped into an initial class which constitutes the initial/total bounding box that includes the entire text of the page.

![](Transpro_gr_files/image031.png)

Subsequently, this is divided into smaller classes concerning the dimensions of the line bounding boxes for each page.

![](Transpro_gr_files/image032.png)
Finally, these classes are also divided into even smaller ones, this time at word level. That is, the coordinates are included as well as the text that corresponds to each word.

![](Transpro_gr_files/image033.png)
[^1]: G. Nagy and S. Seth, "Hierarchical representation of optically scanned documents," International conference on Pattern Recognition, 1984

[^2]: B. Gatos, I. Pratikakis, S. Perantonis, Adaptive degraded document image binarization, Pattern Recognition 39 (2006) 317--327.
