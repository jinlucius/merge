<?php
if ($_SERVER["REQUEST_METHOD"] == "POST") {
    $name    = $_POST['name'];
    $email   = $_POST['email'];
    $message = $_POST['message'];

    $to      = "your-email@example.com";   // jaha email bhejna hai
    $subject = "New Form Submission";
    $body    = "Name: $name\nEmail: $email\nMessage: $message";
    $headers = "From: noreply@yourwebsite.com";

    if (mail($to, $subject, $body, $headers)) {
        echo "Message sent successfully!";
    } else {
        echo "Failed to send message.";
    }
}
?>
