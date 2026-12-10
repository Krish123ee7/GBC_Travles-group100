function show_flight_search() {
    var flight_search = document.getElementById("flight-search");
    var hotel_search = document.getElementById("hotel-search");

    if (flight_search && hotel_search) {
        flight_search.style.display = "block";
        hotel_search.style.display = "none";
    }
}

function show_hotel_search() {
    var flight_search = document.getElementById("flight-search");
    var hotel_search = document.getElementById("hotel-search");

    if (flight_search && hotel_search) {
        flight_search.style.display = "none";
        hotel_search.style.display = "block";
    }
}