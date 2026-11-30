-- Groups and event categories could not be deleted while a pending DeletionNotification
-- referenced them. The notification only needs them for display ("Sonstiges" as fallback),
-- so the reference is cleared instead.

alter table "api"."DeletionNotification" drop constraint "DeletionNotification_EventCategory_fkey";

alter table "api"."DeletionNotification" add constraint "DeletionNotification_EventCategory_fkey" FOREIGN KEY ("EventCategory") REFERENCES api."EventCategories"("Id") ON DELETE SET NULL not valid;

alter table "api"."DeletionNotification" validate constraint "DeletionNotification_EventCategory_fkey";

alter table "api"."DeletionNotification" drop constraint "DeletionNotification_Group_fkey";

alter table "api"."DeletionNotification" add constraint "DeletionNotification_Group_fkey" FOREIGN KEY ("Group") REFERENCES api."Groups"("Id") ON DELETE SET NULL not valid;

alter table "api"."DeletionNotification" validate constraint "DeletionNotification_Group_fkey";
