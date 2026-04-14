<?php
if ($_SERVER["REQUEST_METHOD"] == "POST") {
    $to = "info@mergeglobal.in";   // receiver email
    $from = "info@mergeglobal.in"; // sender & reply

    // Collect form data
    $port_loading = $_POST['port_loading'];
    $port_destination = $_POST['port_destination'];
    $container_type = $_POST['container_type'];
    $stuffing_mode = $_POST['stuffing_mode'];
    $terms = $_POST['terms'];
    $hs_code = $_POST['hs_code'];
    $length = $_POST['length'];
    $width = $_POST['width'];
    $height = $_POST['height'];
    $dimension_unit = $_POST['dimension_unit'];
    $pickup_address = $_POST['pickup_address'];
    $delivery_address = $_POST['delivery_address'];
    $cargo_weight = $_POST['cargo_weight'];
    $items = $_POST['items'];
    $cargo_value = $_POST['cargo_value'];
    $haze_cargo = isset($_POST['haze_cargo']) ? "Yes" : "No";

    $subject = "New Container & Cargo Inquiry";

    $message = "
    Routes:
    Port of Loading: $port_loading
    Port of Destination: $port_destination

    Package Details:
    Container Type: $container_type
    Stuffing Mode: $stuffing_mode
    Terms: $terms
    HS Code: $hs_code
    Dimension: $length x $width x $height $dimension_unit

    Pick and Drop Address:
    Pickup Address: $pickup_address
    Delivery Address: $delivery_address

    Cargo Details:
    Cargo Weight: $cargo_weight kg
    Items: $items
    Cargo Value: $cargo_value
    Hazardous Cargo: $haze_cargo
    ";

    $headers = "From: $from\r\nReply-To: $from";

    if(mail($to, $subject, $message, $headers)){
        echo "Thank you! Your container & cargo inquiry has been sent.";
    } else {
        echo "Sorry! There was an error sending your inquiry.";
    }
}
?>
