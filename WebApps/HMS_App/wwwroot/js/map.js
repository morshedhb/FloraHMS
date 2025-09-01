
/*
window.initializeMap = function (coordinates) {
    var map = new google.maps.Map(document.getElementById('google-map'), {
        center: { lat: 35.900198, lng: -5.651702 }, // Adjust center as needed
        zoom: 8
    });

    var pathCoordinates = coordinates.map(function (coordinate) {
        return { lat: coordinate[1], lng: coordinate[0] };
    });

    var polyline = new google.maps.Polyline({
        path: pathCoordinates,
        geodesic: true,
        strokeColor: '#FF0000',
        strokeOpacity: 1.0,
        strokeWeight: 2
    });

    polyline.setMap(map);
}

*/
window.initializeMap = function (coordinates) {
    // Calculate the center point based on the provided coordinates
    var centerLat = 0;
    var centerLng = 0;

    for (var i = 0; i < coordinates.length; i++) {
        centerLat += coordinates[i][1];
        centerLng += coordinates[i][0];
    }

    centerLat /= coordinates.length;
    centerLng /= coordinates.length;

    var map = new google.maps.Map(document.getElementById('google-map'), {
        center: { lat: centerLat, lng: centerLng }, // Center based on provided coordinates
        zoom: 4
    });

    var pathCoordinates = coordinates.map(function (coordinate) {
        return { lat: coordinate[1], lng: coordinate[0] };
    });

    var polyline = new google.maps.Polyline({
        path: pathCoordinates,
        geodesic: true,
        strokeColor: '#FF0000',
        strokeOpacity: 1.0,
        strokeWeight: 2
    });

    polyline.setMap(map);
}
