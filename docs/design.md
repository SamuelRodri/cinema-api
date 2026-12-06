# Project Cinema – Design Document

Project Cinema is an API that allows cinema managers to schedule film
screenings. For each screening, the manager selects the film, auditorium,
date, and start time. Box office staff can also sell tickets for scheduled screenings.

## Use cases

### <u>Use Case 1: Schedule a film screening</u>

**Actor:** Cinema manager

**Goal:** Schedule a screening of a film in a specific place and time.

**Main Flow:**
1. The cinema manager selects an auditorium to schedule a film.
2. The cinema manager selects a film from the cinema's catalogue to schedule in that auditorium.
3. The cinema manager selects the date and start time.
4. The system checks that the auditorium is available and schedules the screening.

**Alternative A:** If the selected auditorium is unavailable for the screening, the system rejects the request 
and tells the manager that the auditorium is unavailable

### <u>Use Case 2: View the screening schedule</u>

**Actor:** Cinema manager

**Goal:** View the screening schedule for a specific auditorium on a selected date

**Main Flow:** 
1. The cinema manager selects an auditorium and a date.
2. The system shows screening information for that auditorium on that date, ordered by start time.

**Optional flow — View screening details**

1. The cinema manager selects a screening from the schedule.
2. The system displays the details of the selected screening.

### <u>Use Case 3: Cancel a screening</u>

**Actor:** Cinema manager

**Goal:** Cancel a screening in a specific auditorium

**Main Flow:**
1. The cinema manager selects an auditorium and a date.
2. The cinema manager selects a screening and chooses to cancel it.
3. The system marks the screening as cancelled.

**Alternative A:** If at least one ticket has been sold for the screening, the system rejects the cancellation request 
and informs the manager that tickets have already been sold.

**Alternative B:** If the screening has already started, the system rejects the cancellation request and informs the 
manager that the screening has already started.

### <u>Use Case 4: Update a screening</u>

**Actor:** Cinema manager

**Goal:** Change the film, date, or start time of a scheduled screening.

**Main Flow:**
1. The cinema manager selects an auditorium and a date.
2. The cinema manager selects a screening from the schedule.
3. The cinema manager changes the film, the date, or the start time.
4. The system checks that the auditorium is available for the full duration of the updated screening, saves the changes, 
and confirms the update to the manager.

**Alternative A:** If the selected auditorium is unavailable for the screening, the system rejects the request 
and tells the manager that the auditorium is unavailable

### <u>Use Case 5: Sell tickets for a screening</u>

**Actor:** Box office staff

**Goal:** Sell one or more tickets for a specific screening.

**Main Flow:**

1. The box office clerk selects a screening.
2. The clerk enters the number of tickets requested.
3. The system checks that enough tickets are available for that screening.
4. The system records the sale and confirms the number of tickets sold.

**Alternative A:** If the selected screening is no longer open for ticket sales, the system rejects the sale and informs the clerk.

**Alternative B:** If fewer seats are available than requested, the system rejects the sale and tells the clerk how many seats remain.

## Business Rules

### BR-01. Screenings in the same auditorium must not overlap.

### BR-02. Only films in cinema's catalogue can be scheduled for a screening.

### BR-03. A screening that has already started cannot be canceled.

### BR-04. A screening cannot be canceled if at least one ticket has been sold for it.

### BR-05. A screening that has already started cannot be updated.

### BR-06. A screening cannot be updated if at least one ticket has been sold for it.

### BR-07. Tickets cannot be sold for a sold-out screening.

### BR-08. Tickets cannot be sold for a screening that has already started.


## Domain Model

### Screening

**Description:** A scheduled showing of a film in a auditorium.

**Data:**
- Start date and time.
- End date and time, calculated from the start time and film's duration.


**Relationships:**
- Each screening shows one film. A film can have multiple screenings.
- Each screening takes places in one auditorium. An auditorium can host multiple screenings.

### Auditorium

**Description:** Physical space where a screening takes place.

**Data:**
- Auditorium number.
- Total number of seats.

**Relationships:**
- An auditorium can host zero or multiple screenings. Each screening takes place in exactly one auditorium.

### Film

**Description:** A film in the cinema’s catalogue that can be scheduled for a screening.

**Data:**
- Title.
- Running time in minutes.
- Synopsis.

**Relationships:**
- A film can have zero or more screenings. Each screening shows exactly one film.

### Ticket

**Description:** A reservation for an screening

**Data:**
- Screening data
- Price

**Relationships:**
- A ticket belongs to exactly one screening. A screening can have zero or more tickets sold.


## API endpoints

### Schedule a film screening

**Use Case:** UC 1 - Schedule a film screening

**Method and path:** `POST /screenings`

**Request body**

```json
{
	"filmId": 12,
	"auditoriumId": 3,
	"startsAt": "2026-11-30T18:00:00Z"
}
```

The system calculates the end time using the film's running time

**Success response**

`201 Created` - The screening was scheduled successfully.

```json
{
	"id": 42,
	"auditoriumId": 3,
	"startsAt": "2026-11-30T18:00:00Z",
	"endsAt": "2026-12-05T20:00:00Z",
	"film": {
      "id": 12,
      "title": "The Last Lighthouse"
    }
}
```

**Error responses**

| Status | When it occurs |
|---|---|
| `400 Bad Request` | A required field is missing or has an invalid format. |
| `404 Not Found` | The film or auditorium does not exist. |
| `409 Conflict` | The screening would overlap with another screening in the same auditorium. |

### View the screening schedule

**Use Case:** 2 - View the screening schedule

**Method and path:** `GET /screenings?auditoriumId=12&date=2026-12-05`

**Required query parameters:**

- `auditoriumId`: The ID of the auditorium.
- `date`: The schedule date in `YYYY-MM-DD` format.

**Sucess response**

`200 OK` - Returns the screenings scheduled for the selected auditorium and date, ordered by start time.

**Response body example:**

```json
[
  {
    "id": 42,
	"auditoriumId": 12,
    "startsAt": "2026-12-05T18:00:00Z",
    "endsAt": "2026-12-05T20:49:00Z",
	"film": {
      "id": 12,
      "title": "The Last Lighthouse"
    }
  }
]
```

**Error response**
| Status | When it occurs |
|---|---|
| `400 Bad Request` | A required field is missing or has an invalid format. |
| `404 Not Found` | The auditorium does not exist. |


### View a screening details

**Use Case:** 2 - View the screening schedule

**Method and path:** `GET /screenings/{screeningId}`

**Example request:** `GET /screenigns/42`

**Success response**

`200 OK` - Returns the data from a specific screening.

**Response body example:**

```json
{
    "id": 42,
    "filmTitle": "Interstellar",
    "startsAt": "2026-12-05T18:00:00Z",
    "endsAt": "2026-12-05T20:49:00Z",
	"film": {
      "id": 12,
      "title": "The Last Lighthouse"
    }
}
```

**Error response**
| Status | When it occurs |
|---|---|
| `400 Bad Request` | The screening ID is not a valid integer. |
| `404 Not Found` | The screening does not exist or has been canceled. |


### Cancel a screening

**Use Case:** 3 - Cancel a screening

**Method and path:** `DELETE /screenings/{screeningId}

**Example request:** `DELETE /screenings/42`

**Success response**

`204 No Content` — The screening was canceled and removed from the schedule.

**Error response**
| Status | When it occurs |
|---|---|
| `400 Bad Request` | The screening ID is not a valid integer. |
| `404 Not Found` | The screening does not exist or has been canceled. |
| `409 Conflict` | The screening has already started or at least one ticket has been sold for it. |


### Update a screening

**Use Case:** 4 - Update a screening

**Method and path:** `PATCH /screenings/{screeningId}`

**Example request:** `PATCH /screenigns/42`

**Request body example:**

```json
{
  "startsAt": "2027-12-05T18:00:00Z"
}
```

The request must include at least one of the following fields: `filmId` or `startsAt`.
Omitted fields keep their current values. The system calculates `endsAt` from the start time and the film’s running time.

**Success response**

`200 OK` — Returns the updated screening, including its recalculated end time.

**Response body example:**

```json
{
    "id": 42,
	"film": {
      "id": 12,
      "title": "The Last Lighthouse"
    }
    "startsAt": "2027-12-05T18:00:00Z",
    "endsAt": "2027-12-05T20:49:00Z"
}
```

**Error response**
| Status | When it occurs |
|---|---|
| `400 Bad Request` | The screening ID is not a valid integer. |
| `404 Not Found` | The screening does not exist or has been canceled. |
| `409 Conflict` | The screening has already started, at least one ticket has been sold for it, or the updated screening would overlap with another screening in the same auditorium. |


### Sell tickets for a screening

**Use Case:** 5 - Sell tickets for a screening

**Method and path:** `POST /screenings/{screeningId}/tickets`

**Example request:** `POST /screenings/42/tickets`

**Request body example:**

```json
{
  "quantity": 3
}
```

**Success response**

`201 Created` - The tickets were sold.

**Error response**
| Status | When it occurs |
|---|---|
| `400 Bad Request` | The screening ID is not a valid integer, or `quantity` is missing or is not a positive integer. |
| `404 Not Found` | The screening does not exist or has been canceled. |
| `409 Conflict` | The screening has already started or fewer seats are available than requested. |