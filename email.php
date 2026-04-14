<?php
if($_SERVER["REQUEST_METHOD"] == "POST") {
    $name     = $_POST['name'];
    $freight  = $_POST['freight'];
    $email    = $_POST['email'];
    $phone    = $_POST['phone'];

    // Your email (for both receiving and sending)
    $to = "info@mergeglobal.in";  

    $subject = "New Form Submission from Website";

    $message = "
    Name: $name\n
    Freight: $freight\n
    Email: $email\n
    Phone: $phone\n
    ";

    // Using your same email as sender
    $headers = "From: $to\r\n";
    $headers .= "Reply-To: $email\r\n";  // so you can reply directly to user

    if(mail($to, $subject, $message, $headers)) {
        echo "Thank you! Your form has been submitted.";
    } else {
        echo "Sorry, something went wrong. Please try again.";
    }
}
?>
