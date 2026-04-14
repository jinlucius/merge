// Wait for page to load
window.addEventListener("load", function(){
  setTimeout(function(){
    // Hide image
    document.getElementById("fallbackImg").style.display = "none";
    // Show video
    document.getElementById("bgVideo").style.display = "block";
  }, 2000); // 2000 ms = 2 seconds delay
});
