# MaximumWidthRequest and Margin on the same view cut off wrapped text

.NET MAUI 10.0.130, iOS and Android.

Run the app and compare the two boxes on the page. They hold the same text, and end with "END".

- **Pink:** `MaximumWidthRequest` and `Margin` are both on the `Border`. The last line is cut off.
- **Green:** `MaximumWidthRequest` is on a `Grid` around the `Border` that has the `Margin`. All of the text shows.

The text below each box gives the size it was laid out at and the height its text needs.
